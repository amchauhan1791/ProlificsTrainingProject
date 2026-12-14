using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.B2BPortal.Models;
using Nop.Plugin.Misc.B2BPortal.Security;
using Nop.Plugin.Misc.B2BPortal.Services.Diagnostics;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;

/// <summary>
/// Day 10 - Admin "Diagnostics" page: health checks of the plugin, connection tests, task repair and cache reset
/// </summary>
[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class B2BDiagnosticsAdminController : BasePluginController
{
    #region Fields

    protected readonly IB2BDiagnosticsService _diagnosticsService;
    protected readonly IDateTimeHelper _dateTimeHelper;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IPermissionService _permissionService;

    #endregion

    #region Ctor

    public B2BDiagnosticsAdminController(IB2BDiagnosticsService diagnosticsService,
        IDateTimeHelper dateTimeHelper,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPermissionService permissionService)
    {
        _diagnosticsService = diagnosticsService;
        _dateTimeHelper = dateTimeHelper;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
    }

    #endregion

    #region Utilities

    protected virtual async Task<string> GetResourceAsync(string key)
    {
        return await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.{key}");
    }

    protected virtual async Task<IActionResult> DiagnosticsViewAsync(bool testConnections)
    {
        var model = new DiagnosticsModel
        {
            Checks = await _diagnosticsService.RunChecksAsync(testConnections),
            ConnectionsTested = testConnections,
            CheckedOn = (await _dateTimeHelper.ConvertToUserTimeAsync(DateTime.UtcNow, DateTimeKind.Utc)).ToString("G")
        };

        return View("~/Plugins/Misc.B2BPortal/Views/Diagnostics.cshtml", model);
    }

    #endregion

    #region Methods

    public async Task<IActionResult> Index()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        return await DiagnosticsViewAsync(false);
    }

    [HttpPost, ActionName("Index")]
    [FormValueRequired("connections")]
    public async Task<IActionResult> TestConnections()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        return await DiagnosticsViewAsync(true);
    }

    [HttpPost, ActionName("Index")]
    [FormValueRequired("repairtask")]
    public async Task<IActionResult> RepairTask(string repairtask)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        if (await _diagnosticsService.RepairTaskAsync(repairtask))
            _notificationService.SuccessNotification(await GetResourceAsync("Diagnostics.TaskRepaired"));
        else
            _notificationService.ErrorNotification(await GetResourceAsync("Diagnostics.TaskNotFound"));

        return RedirectToAction("Index");
    }

    [HttpPost, ActionName("Index")]
    [FormValueRequired("clearcache")]
    public async Task<IActionResult> ClearCache()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        await _diagnosticsService.ClearPluginCacheAsync();
        _notificationService.SuccessNotification(await GetResourceAsync("Diagnostics.CacheCleared"));

        return RedirectToAction("Index");
    }

    #endregion
}
