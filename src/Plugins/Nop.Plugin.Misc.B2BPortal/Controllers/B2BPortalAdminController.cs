using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Plugin.Misc.B2BPortal.Factories;
using Nop.Plugin.Misc.B2BPortal.Models;
using Nop.Plugin.Misc.B2BPortal.Models.B2BCustomerAccounts;
using Nop.Plugin.Misc.B2BPortal.Security;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class B2BPortalAdminController : BasePluginController
{
    #region Fields
    protected readonly IB2BAccountSyncService _accountSyncService;
    protected readonly IB2BCustomerAccountService _accountService;
    protected readonly IB2BCustomerAccountModelFactory _accountModelFactory;
    protected readonly ICustomerService _customerService;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IPermissionService _permissionService;
    protected readonly ISettingService _settingService;
    protected readonly IStoreContext _storeContext;
    protected readonly IStoreService _storeService;
    #endregion

    #region Ctor
    public B2BPortalAdminController(IB2BAccountSyncService accountSyncService,
        IB2BCustomerAccountService accountService,
        IB2BCustomerAccountModelFactory accountModelFactory,
        ICustomerService customerService,
        ILocalizationService localizationService,   
        INotificationService notificationService,
        IPermissionService permissionService,
        ISettingService settingService,
        IStoreContext storeContext,
        IStoreService storeService)
    {
        _accountSyncService = accountSyncService;
        _accountService = accountService;
        _accountModelFactory = accountModelFactory;
        _customerService = customerService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _storeService = storeService;
        _permissionService = permissionService;
        _settingService = settingService;
        _storeContext = storeContext;
    }
    #endregion

    #region Methods
    public async Task<IActionResult> Configure() 
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<B2BPortalSettings>(storeScope);

        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            PortalTitle = settings.PortalTitle,
            AllowCustomerRoleSystemName = B2BPortalDefaults.ParseRoleSystemNames(settings.AllowCustomerRoleSystemName),
            MinimumOrderAmount = settings.MinimumOrderAmount,
            ErpBaseUrl = settings.ErpBaseUrl,
            ErpApiKey = settings.ErpApiKey,
            ErpTimeoutSeconds = settings.ErpTimeoutSeconds,
            ErpRetryCount = settings.ErpRetryCount,
            WebhookApiKey = settings.WebhookApiKey,
            ActiveStoreScopeConfiguration = storeScope
        };

        //every customer role of the store (Administrators, Registered, Guests, Vendors, custom roles...) for the multi-select
        var roles = await _customerService.GetAllCustomerRolesAsync();
        model.AvailableCustomerRoles = roles
            .Select(role => new SelectListItem { Text = role.Name, Value = role.SystemName })
            .ToList();

        if (storeScope > 0)
        {
            model.Enabled_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.Enabled, storeScope);
            model.PortalTitle_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.PortalTitle, storeScope);
            model.AllowCustomerRoleSystemName_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.AllowCustomerRoleSystemName, storeScope);
            model.MinimumOrderAmount_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.MinimumOrderAmount, storeScope);
            model.ErpBaseUrl_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.ErpBaseUrl, storeScope);
            model.ErpApiKey_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.ErpApiKey, storeScope);
            model.ErpTimeoutSeconds_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.ErpTimeoutSeconds, storeScope);
            model.ErpRetryCount_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.ErpRetryCount, storeScope);
            model.WebhookApiKey_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.WebhookApiKey, storeScope);
        }

        return View("~/Plugins/Misc.B2BPortal/Views/Configure.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        if (!ModelState.IsValid)
            return await Configure();


        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<B2BPortalSettings>(storeScope);


        settings.Enabled = model.Enabled;
        settings.PortalTitle = model.PortalTitle;
        //multi-select -> comma-separated system names (empty = any registered customer)
        settings.AllowCustomerRoleSystemName = string.Join(",", model.AllowCustomerRoleSystemName ?? new List<string>());
        settings.MinimumOrderAmount = model.MinimumOrderAmount;
        settings.ErpBaseUrl = model.ErpBaseUrl;
        settings.ErpApiKey = model.ErpApiKey;
        settings.ErpTimeoutSeconds = model.ErpTimeoutSeconds;
        settings.ErpRetryCount = model.ErpRetryCount;
        settings.WebhookApiKey = model.WebhookApiKey;

        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.Enabled, model.Enabled_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.PortalTitle, model.PortalTitle_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.AllowCustomerRoleSystemName, model.AllowCustomerRoleSystemName_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.MinimumOrderAmount, model.MinimumOrderAmount_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.ErpBaseUrl, model.ErpBaseUrl_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.ErpApiKey, model.ErpApiKey_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.ErpTimeoutSeconds, model.ErpTimeoutSeconds_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.ErpRetryCount, model.ErpRetryCount_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.WebhookApiKey, model.WebhookApiKey_OverrideForStore, storeScope, false);
        //now clear settings cache

        await _settingService.ClearCacheAsync();

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return await Configure();
    }

    public async Task<IActionResult> ListAccounts() 
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //preapre model
        var model = await _accountModelFactory.PrepareB2BCustomerAccountSearchModelAsync(new B2BCustomerAccountSearchModel());

        return View("~/Plugins/Misc.B2BPortal/Views/Accounts.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> ListAccounts(B2BCustomerAccountSearchModel searchModel) 
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var model = await _accountModelFactory.PrepareB2BCustomerAccountListModelAsync(searchModel);
        
        return Json(model);
    }

    [HttpPost]
    public virtual async Task<IActionResult> SyncNow()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var (created, updated) = await _accountSyncService.SyncAsync();

        _notificationService.SuccessNotification(string.Format(
            await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.B2BCustomerAccount.SyncNow.Success"), created, updated));

        return RedirectToAction(nameof(ListAccounts));
    }
    #endregion
}
