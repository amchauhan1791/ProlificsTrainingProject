using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Misc.B2BPortal.Models;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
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
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IPermissionService _permissionService;
    protected readonly ISettingService _settingService;
    protected readonly IStoreContext _storeContext;
    #endregion

    #region Ctor
    public B2BPortalAdminController(ILocalizationService localizationService,
        INotificationService notificationService,
        IPermissionService permissionService,
        ISettingService settingService,
        IStoreContext storeContext)
    {
        _localizationService = localizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
        _settingService = settingService;
        _storeContext = storeContext;
    }
    #endregion

    #region Methods
    public async Task<IActionResult> Configure() 
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePlugins))
            return AccessDeniedView();

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<B2BPortalSettings>(storeScope);

        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            PortalTitle = settings.PortalTitle,
            AllowCustomerRoleSystemName = settings.AllowCustomerRoleSystemName,
            MinimumOrderAmount = settings.MinimumOrderAmount,
            ErpBaseUrl = settings.ErpBaseUrl,
            ActiveStoreScopeConfiguration = storeScope
        };

        if (storeScope > 0)
        {
            model.Enabled_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.Enabled, storeScope);
            model.PortalTitle_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.PortalTitle, storeScope);
            model.AllowCustomerRoleSystemName_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.AllowCustomerRoleSystemName, storeScope);
            model.MinimumOrderAmount_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.MinimumOrderAmount, storeScope);
            model.ErpBaseUrl_OverrideForStore = await _settingService.SettingExistsAsync(settings, x => x.ErpBaseUrl, storeScope);
        }

        return View("~/Plugins/Misc.B2BPortal/Views/Configure.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePlugins))
            return AccessDeniedView();

        if (!ModelState.IsValid)
            return await Configure();


        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<B2BPortalSettings>(storeScope);


        settings.Enabled = model.Enabled;
        settings.PortalTitle = model.PortalTitle;
        settings.AllowCustomerRoleSystemName = model.AllowCustomerRoleSystemName;
        settings.MinimumOrderAmount = model.MinimumOrderAmount;
        settings.ErpBaseUrl = model.ErpBaseUrl;

        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.Enabled, model.Enabled_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.PortalTitle, model.PortalTitle_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.AllowCustomerRoleSystemName, model.AllowCustomerRoleSystemName_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.MinimumOrderAmount, model.MinimumOrderAmount_OverrideForStore, storeScope, false);
        await _settingService.SaveSettingOverridablePerStoreAsync(settings, x => x.ErpBaseUrl, model.ErpBaseUrl_OverrideForStore, storeScope, false);
        //now clear settings cache

        await _settingService.ClearCacheAsync();

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return await Configure();
    }

    #endregion
}
