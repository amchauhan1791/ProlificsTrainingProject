using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.ERP;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;
public class B2BApiController : BasePluginController
{
    #region Fields

    protected readonly B2BPortalSettings _b2bPortalSettings;
    protected readonly IB2BErpOrderExportService _orderExportService;

    #endregion

    #region Ctor

    public B2BApiController(B2BPortalSettings b2bPortalSettings,
        IB2BErpOrderExportService orderExportService)
    {
        _b2bPortalSettings = b2bPortalSettings;
        _orderExportService = orderExportService;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// X-Api-Key must match B2BPortalSettings.WebhookApiKey. Constant-time compare: no timing hints about the key.
    /// An empty key in the settings switches the API off.
    /// </summary>
    protected virtual bool IsAuthorized()
    {
        var expected = _b2bPortalSettings.WebhookApiKey;
        if (string.IsNullOrEmpty(expected) || !Request.Headers.TryGetValue(B2BPortalDefaults.ApiKeyHeader, out var provided))
            return false;

        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(provided.ToString()));
    }

    #endregion

    #region Methods

    /// <summary>
    /// GET api/b2b/v1/orders/{nopOrderId} - export state of one order
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetOrder(int nopOrderId)
    {
        if (!IsAuthorized())
            return Unauthorized(new { error = "Invalid or missing X-Api-Key header" });

        var export = await _orderExportService.GetExportByOrderIdAsync(nopOrderId);
        if (export is null)
            return NotFound(new { error = $"Order {nopOrderId} is not an ERP order" });

        return Ok(new
        {
            nopOrderId = export.OrderId,
            erpAccountNumber = export.ErpAccountNumber,
            exportStatus = ErpExportStatus.GetName(export.StatusId),
            attempts = export.Attempts,
            lastError = export.LastError,
            erpOrderNumber = export.ErpOrderNumber,
            erpStatus = export.ErpStatus,
            trackingNumber = export.TrackingNumber,
            erpStatusChangedOnUtc = export.ErpStatusChangedOnUtc
        });
    }

    /// <summary>
    /// POST api/b2b/v1/orders/{nopOrderId}/status - the ERP webhook (Pending > Confirmed > Shipped > Delivered)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> UpdateOrderStatus(int nopOrderId, [FromBody] ErpOrderStatusWebhook model)
    {
        if (!IsAuthorized())
            return Unauthorized(new { error = "Invalid or missing X-Api-Key header" });

        if (model is null || string.IsNullOrWhiteSpace(model.Status) || string.IsNullOrWhiteSpace(model.ErpOrderNumber))
            return BadRequest(new { error = "erpOrderNumber and status are required" });

        if (model.NopOrderId != 0 && model.NopOrderId != nopOrderId)
            return BadRequest(new { error = "nopOrderId in the URL and in the body differ" });

        //answer quickly: the ERP waits for us. Only a database update here, no heavy work
        var result = await _orderExportService.ApplyErpStatusAsync(nopOrderId, model);

        return result switch
        {
            ErpStatusUpdateResult.NotFound => NotFound(new { error = $"Order {nopOrderId} is not an ERP order" }),
            ErpStatusUpdateResult.OrderNumberMismatch => Conflict(new { error = $"Order {nopOrderId} belongs to another ERP order" }),
            //200 for an old/duplicate message too, otherwise the sender would keep retrying it
            ErpStatusUpdateResult.IgnoredOlder => Ok(new { updated = false, reason = "older or repeated status" }),
            _ => Ok(new { updated = true })
        };
    }

    #endregion
}
