using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Plugin.Misc.B2BPortal.Models.Search;
using Nop.Plugin.Misc.B2BPortal.Security;
using Nop.Plugin.Misc.B2BPortal.Services.Search;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class B2BSearchAdminController : BasePluginController
{
    #region Fields
    protected readonly CatalogSettings _catalogSettings;
    protected readonly ICustomerService _customerService;
    protected readonly IDateTimeHelper _dateTimeHelper;
    protected readonly IB2BSearchIndexService _searchIndexService;
    protected readonly IB2BSearchService _searchService;
    protected readonly IBaseAdminModelFactory _baseAdminModelFactory;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IPermissionService _permissionService;
    protected readonly IProductService _productService;
    protected readonly ISettingService _settingService;
    protected readonly IStoreService _storeService;
    #endregion

    
    #region Ctor

    public B2BSearchAdminController(CatalogSettings catalogSettings,
        ICustomerService customerService,
        IDateTimeHelper dateTimeHelper,
        IB2BSearchIndexService searchIndexService,
        IB2BSearchService searchService,
        IBaseAdminModelFactory baseAdminModelFactory,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPermissionService permissionService,
        IProductService productService,
        ISettingService settingService,
        IStoreService storeService)
    {
        _catalogSettings = catalogSettings;
        _customerService = customerService;
        _dateTimeHelper = dateTimeHelper;
        _searchIndexService = searchIndexService;
        _searchService = searchService;
        _baseAdminModelFactory = baseAdminModelFactory;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
        _productService = productService;
        _settingService = settingService;
        _storeService = storeService;
    }

    #endregion

    #region Utilities

    protected async Task<SearchConfigurationModel> PreapreModelAsync(SearchConfigurationModel model = null) 
    {
        var settings = await _settingService.LoadSettingAsync<B2BSearchSettings>();
        model ??= new SearchConfigurationModel
        {
            ApplicationId = settings.ApplicationId,
            SearchApiKey = settings.SearchApiKey,
            AdminApiKey = settings.AdminApiKey,
            IndexName = settings.IndexName,
            HostOverride = settings.HostOverride,
            SearchTimeoutMilliseconds = settings.SearchTimeoutMilliseconds,
            MaxHits = settings.MaxHits,
        };

        model.IsActiveSearchProvider = B2BPortalDefaults.SystemName.Equals(_catalogSettings.ActiveSearchProviderSystemName, StringComparison.InvariantCultureIgnoreCase);
        model.LastIndexedOn = settings.LastIndexOnUtc.HasValue
            ? (await _dateTimeHelper.ConvertToUserTimeAsync(settings.LastIndexOnUtc.Value, DateTimeKind.Utc)).ToString("g")
            : await GetResourceAsync("Search.NeverIndexed");

        model.AvailableStores.Clear();
        await _baseAdminModelFactory.PrepareStoresAsync(model.AvailableStores);
        if (model.TestStoreId == 0 && model.AvailableStores.Any())
            model.TestStoreId = int.Parse(model.AvailableStores[0].Value);

        return model;
    }
    protected IActionResult ConfigureView(SearchConfigurationModel model) 
    {
        return View("~/Plugins/Misc.B2BPortal/Views/SearchConfigure.cshtml", model);
    }

    protected async Task<string> GetResourceAsync(string key) 
    {
        return await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.{key}");
    }
    #endregion

    #region Methods
    public async Task<IActionResult> Configure() 
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var model = await PreapreModelAsync();
        return ConfigureView(model);
    }

    [HttpPost, ActionName("Configure")]
    [FormValueRequired("save")]
    public async Task<IActionResult> Configure(SearchConfigurationModel model) 
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var settings = await _settingService.LoadSettingAsync<B2BSearchSettings>();
        var indexChanged = !string.Equals(settings.IndexName, model.IndexName?.Trim(), StringComparison.Ordinal) ||
            !string.Equals(settings.ApplicationId, model.ApplicationId?.Trim(), StringComparison.Ordinal);

        settings.ApplicationId = model.ApplicationId?.Trim();
        settings.SearchApiKey = model.SearchApiKey?.Trim();
        settings.AdminApiKey = model.AdminApiKey?.Trim();
        settings.IndexName = model.IndexName?.Trim();
        settings.HostOverride = model.HostOverride?.Trim();
        settings.SearchTimeoutMilliseconds = model.SearchTimeoutMilliseconds;
        settings.MaxHits = model.MaxHits;
        if (indexChanged)
            settings.LastIndexOnUtc = null;
        await _settingService.SaveSettingAsync(settings);

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return RedirectToAction("Configure");
    }

    [HttpPost, ActionName("Configure")]
    [FormValueRequired("activate")]
    public async Task<IActionResult> Activate() 
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var active = B2BPortalDefaults.SystemName.Equals(_catalogSettings.ActiveSearchProviderSystemName, StringComparison.InvariantCultureIgnoreCase);
        _catalogSettings.ActiveSearchProviderSystemName = active ? string.Empty : B2BPortalDefaults.SystemName;
        await _settingService.SaveSettingAsync(_catalogSettings, settings => settings.ActiveSearchProviderSystemName);

        _notificationService.SuccessNotification(await GetResourceAsync(active ? "Search.Deactivated" : "Search.Activated"));

        return RedirectToAction("Configure");
    }

    [HttpPost, ActionName("Configure")]
    [FormValueRequired("rebuild")]
    public async Task<IActionResult> Rebuild() 
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        try
        {
            var count = await _searchIndexService.RebuildIndexAsync();
            _notificationService.SuccessNotification(string.Format(await GetResourceAsync("Search.Rebuild"), count));
        }
        catch (AlgoliaException ex)
        {
            _notificationService.ErrorNotification(string.Format(await GetResourceAsync("Search.RebuildFailed"), ex.Message));
        }
        return RedirectToAction("Configure");
    }

    [HttpPost, ActionName("Configure")]
    [FormValueRequired("test")]
    public async Task<IActionResult> Test(SearchConfigurationModel model) 
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var testModel = await PreapreModelAsync();
        testModel.TestKeywords = model.TestKeywords;
        testModel.TestStoreId = model.TestStoreId;
        testModel.TestCustomerEmail = model.TestCustomerEmail;

        IList<int> roleIds;
        if (string.IsNullOrWhiteSpace(model.TestCustomerEmail))
        {
            var guest = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.GuestsRoleName);
            roleIds = guest is null ? new List<int>() : new List<int> { guest.Id };
        }
        else
        {
            var customer = await _customerService.GetCustomerByEmailAsync(model.TestCustomerEmail.Trim());
            if (customer is null)
            {
                testModel.TestError = await GetResourceAsync("Search.Test.CustomerNotFound");
                return ConfigureView(testModel);
            }
            roleIds = await _customerService.GetCustomerRoleIdsAsync(customer);
        }

        testModel.TestFilters = _searchService.BuildFilters(testModel.TestStoreId, roleIds);
        if (string.IsNullOrWhiteSpace(model.TestKeywords))
            return ConfigureView(testModel);

        try
        {
            var ids = await _searchService.SearchAsync(model.TestKeywords, false, testModel.TestStoreId, roleIds);
            var products = (await _productService.GetProductsByIdsAsync(ids.ToArray())).ToDictionary(p => p.Id);
            testModel.TestResults = ids
                .Select((id, index) => products.TryGetValue(id, out var p) ? $"{index + 1}. #{p.Id} {p.Name} ({p.Sku})" : $"{index + 1}. #{id} (not found in nopCommerce)")
                .ToList();

            if (!ids.Any())
                testModel.TestError = await GetResourceAsync("Search.Test.NoResults");
        }
        catch (AlgoliaException ex)
        {
            testModel.TestError = ex.Message;            
        }
        return ConfigureView(testModel);
    }
    #endregion
}
