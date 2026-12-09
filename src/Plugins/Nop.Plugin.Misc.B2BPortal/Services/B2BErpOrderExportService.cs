using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using Azure;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.ERP;
using Nop.Plugin.Misc.B2BPortal.Services.ERP;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Web.Areas.Admin.Models.Orders;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public class B2BErpOrderExportService : IB2BErpOrderExportService
{
    #region Fields
    protected readonly CurrencySettings _currencySettings;
    protected readonly IB2BCustomerAccountService _customerAccountService;
    protected readonly ICurrencyService _currencyService;
    protected readonly IErpClient _erpClient;
    protected readonly ILogger _logger;
    protected readonly IOrderService _orderService;
    protected readonly IProductService _productService;
    protected readonly IRepository<B2BErpOrderExport> _exportRepository;
    #endregion

    #region Ctor
    public B2BErpOrderExportService(CurrencySettings currencySettings,
        IB2BCustomerAccountService customerAccountService,
        ICurrencyService currencyService,
        IErpClient erpClient,
        ILogger logger,
        IOrderService orderService,
        IProductService productService,
        IRepository<B2BErpOrderExport> exportRepository) 
    {
        _currencySettings = currencySettings;
        _customerAccountService = customerAccountService;
        _currencyService = currencyService;
        _erpClient = erpClient;
        _logger = logger;
        _orderService = orderService;
        _productService = productService;
        _exportRepository = exportRepository;
    }
    #endregion

    #region Utilities

    protected async Task AddOrderNotesAsync(int orderId, string note) 
    {
        await _orderService.InsertOrderNoteAsync(new OrderNote
        {
            OrderId = orderId,
            Note = note,
            DisplayToCustomer = false,
            CreatedOnUtc = DateTime.UtcNow
        });
    }
    protected async Task<ErpCreateOrderRequest> PrepareRequestAsync(Order order, string accountNumber) 
    {
        var primaryCurrency = await _currencyService.GetCurrencyByIdAsync(_currencySettings.PrimaryStoreCurrencyId);

        var request = new ErpCreateOrderRequest
        {
            NopOrderGuid = order.OrderGuid,
            NopOrderId = order.Id,
            AccountNumber = accountNumber,
            OrderTotal = order.OrderTotal,
            Currency = primaryCurrency?.CurrencyCode ?? "USD"
        };

        foreach (var item in await _orderService.GetOrderItemsAsync(order.Id))
        {
            var product = await _productService.GetProductByIdAsync(item.ProductId);

            request.Items.Add(new ErpOrderLine { 
                Sku = await _productService.FormatSkuAsync(product, item.AttributesXml),
                Quantity = item.Quantity,
                UnitPrice = item.UnitPriceExclTax
            });
        }

        return request;
    }
    
    #endregion

    #region Methods
    public virtual async Task<B2BErpOrderExport> QueueOrderAsync(Order order) 
    {
        ArgumentNullException.ThrowIfNull(order);

        var account = await _customerAccountService.GetAccountByCustomerIdAsync(order.CustomerId, order.StoreId)
            ?? await _customerAccountService.GetAccountByCustomerIdAsync(order.CustomerId, 0);

        if (account is null || !account.ISActive)
            return null;

        var exists = await GetExportByOrderIdAsync(order.Id);
        if (exists is not null)
            return exists;

        var export = new B2BErpOrderExport
        {
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            StoreId = order.StoreId,
            ErpAccountNumber = account.ERPAccountNumber,
            StatusId = ErpExportStatus.Pending,
            CreatedOnUtc = DateTime.UtcNow
        };

        await _exportRepository.InsertAsync(export);

        return export;
    }

    public virtual async Task<(int Sent, int Failed, int Waiting)> SendPendingAsync() 
    {
        var now = DateTime.UtcNow;
        var due = await _exportRepository.Table
            .Where(e => e.StatusId == ErpExportStatus.Pending && (e.NextAttemptOnUtc == null || e.NextAttemptOnUtc <= now))
            .OrderBy(x => x.Id)
            .Take(20)
            .ToListAsync();

        foreach (var export in due)
            await SendAsync(export);

        return (due.Count(x => x.StatusId == ErpExportStatus.Sent),
            due.Count(x => x.StatusId == ErpExportStatus.Failed),
            due.Count(x => x.StatusId == ErpExportStatus.Pending));

    }

    public virtual async Task RetryAsync(int exportId) 
    {
        var export = await _exportRepository.GetByIdAsync(exportId);
        if (export is null || export.StatusId == ErpExportStatus.Sent)
            return;

        export.StatusId = ErpExportStatus.Pending;
        export.Attempts = 0;
        export.NextAttemptOnUtc = null;
        await _exportRepository.UpdateAsync(export, false);
    }
    public virtual async Task<B2BErpOrderExport> GetExportByOrderIdAsync(int orderId) 
    {
        return await _exportRepository.Table.FirstOrDefaultAsync(x => x.OrderId == orderId);
    }

    protected virtual async Task SendAsync(B2BErpOrderExport export) 
    {
        var now = DateTime.UtcNow;
        export.Attempts++;

        var order = await _orderService.GetOrderByIdAsync(export.OrderId);
        if (order is null || order.Deleted)
        {
            export.StatusId = ErpExportStatus.Failed;
            export.LastError = "The order is not longer exists";
            await _exportRepository.UpdateAsync(export);
            return;
        }

        try
        {
            var response = await _erpClient.CreateOrderAsync(await PrepareRequestAsync(order, export.ErpAccountNumber));

            export.StatusId = ErpExportStatus.Sent;
            export.ErpOrderNumber = response.ErpOrderNumber;
            export.ErpStatus = response.Status;
            export.SentOnUtc = now;
            export.NextAttemptOnUtc = null;
            export.LastError = null;

            //add order notes
            await AddOrderNotesAsync(order.Id, response.Duplicate
                ? $"ERP: order was already received as {response.ErpOrderNumber} (repeated send, no duplicate created)"
                : $"ERP: order sent, ERP order number {response.ErpOrderNumber}");

        }
        catch (ErpException ex)
        {
            export.LastError += ex.Message;

            if (ex.IsTransient && export.Attempts < B2BPortalDefaults.OrderExportMaxAttempts)
            {
                export.NextAttemptOnUtc = now.AddMinutes(Math.Pow(2, export.Attempts - 1));
            }
            else
            {
                export.StatusId = ErpExportStatus.Failed;
                await AddOrderNotesAsync(order.Id, $"ERP: order FAILED after {export.Attempts} attempts: {ex.Message}");
                await _logger.ErrorAsync($"B2B Portal: order #{order.Id} could not be sent to ERP");
            }
        }

        await _exportRepository.UpdateAsync(export);
    }

    public virtual async Task<IList<B2BErpOrderExport>> GetLatestExportsAsync(int customerId = 0, int count = 100) 
    {
        return await _exportRepository.Table
            .Where(e => customerId == 0 || e.CustomerId == customerId)
            .OrderByDescending(e => e.Id)
            .Take(count)
            .ToListAsync();
    }

    public virtual async Task<ErpStatusUpdateResult> ApplyErpStatusAsync(int orderId, ErpOrderStatusWebhook update) 
    {
        var export = await GetExportByOrderIdAsync(orderId);
        if (export is null)
            return ErpStatusUpdateResult.NotFound;

        if (!string.IsNullOrEmpty(export.ErpOrderNumber) && !export.ErpOrderNumber.Equals(update.ErpOrderNumber, StringComparison.OrdinalIgnoreCase))
            return ErpStatusUpdateResult.OrderNumberMismatch;

        if (export.ErpStatusChangedOnUtc.HasValue && update.ChangedOnUtc <= export.ErpStatusChangedOnUtc.Value)
            return ErpStatusUpdateResult.IgnoredOlder;

        export.ErpOrderNumber ??= update.ErpOrderNumber;
        export.ErpStatus = update.Status;
        export.TrackingNumber = update.TrackingNumber ?? export.TrackingNumber;
        export.ErpStatusChangedOnUtc = update.ChangedOnUtc;
        await _exportRepository.UpdateAsync(export, false);

        await AddOrderNotesAsync(orderId, $"ERP: status {update.Status}" +
            (string.IsNullOrEmpty(update.TrackingNumber) ? string.Empty : $", tracking number {update.TrackingNumber}"));

        return ErpStatusUpdateResult.Updated;
    }
    #endregion
}
