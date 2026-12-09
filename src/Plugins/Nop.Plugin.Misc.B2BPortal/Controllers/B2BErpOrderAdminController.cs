using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models;
using Nop.Plugin.Misc.B2BPortal.Security;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class B2BErpOrderAdminController : BasePluginController
{
    #region Fields

    protected readonly IB2BErpOrderExportService _orderExportService;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IOrderService _orderService;
    protected readonly IPermissionService _permissionService;

    #endregion

    #region Ctor

    public B2BErpOrderAdminController(IB2BErpOrderExportService orderExportService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IOrderService orderService,
        IPermissionService permissionService)
    {
        _orderExportService = orderExportService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _orderService = orderService;
        _permissionService = permissionService;
    }

    #endregion

    #region Methods

    public async Task<IActionResult> List()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var model = new List<ErpOrderExportModel>();
        foreach (var export in await _orderExportService.GetLatestExportsAsync())
        {
            var order = await _orderService.GetOrderByIdAsync(export.OrderId);
            model.Add(new ErpOrderExportModel
            {
                Id = export.Id,
                OrderId = export.OrderId,
                CustomOrderNumber = order?.CustomOrderNumber ?? export.OrderId.ToString(),
                ErpAccountNumber = export.ErpAccountNumber,
                StatusId = export.StatusId,
                StatusName = ErpExportStatus.GetName(export.StatusId),
                Attempts = export.Attempts,
                NextAttemptOnUtc = export.NextAttemptOnUtc,
                LastError = export.LastError,
                ErpOrderNumber = export.ErpOrderNumber,
                ErpStatus = export.ErpStatus,
                TrackingNumber = export.TrackingNumber,
                CreatedOnUtc = export.CreatedOnUtc,
                ErpStatusChangedOnUtc = export.ErpStatusChangedOnUtc
            });
        }

        return View("~/Plugins/Misc.B2BPortal/Views/ErpOrders.cshtml", model);
    }

    /// <summary>
    /// Runs the same code as the scheduled task, on demand
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> SendNow()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var (sent, failed, waiting) = await _orderExportService.SendPendingAsync();
        _notificationService.SuccessNotification(string.Format(
            await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.ErpOrders.SendResult"), sent, failed, waiting));

        return RedirectToAction(nameof(List));
    }

    [HttpPost]
    public async Task<IActionResult> Retry(int id)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        await _orderExportService.RetryAsync(id);

        return RedirectToAction(nameof(List));
    }

    /// <summary>
    /// Queues an existing order (e.g. one placed before the plugin was updated, or the sample-data orders)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> QueueOrder(int orderId)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        var order = await _orderService.GetOrderByIdAsync(orderId);
        if (order is null || order.Deleted)
            _notificationService.ErrorNotification(await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.ErpOrders.OrderNotFound"));
        else if (await _orderExportService.QueueOrderAsync(order) is null)
            _notificationService.WarningNotification(await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.ErpOrders.NotB2B"));

        return RedirectToAction(nameof(List));
    }

    #endregion
}
