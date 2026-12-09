using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.ERP;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public interface IB2BErpOrderExportService
{
    Task<B2BErpOrderExport> QueueOrderAsync(Order order);

    Task<(int Sent, int Failed, int Waiting)> SendPendingAsync();

    Task RetryAsync(int exportId);

    Task<B2BErpOrderExport> GetExportByOrderIdAsync(int orderId);

    Task<IList<B2BErpOrderExport>> GetLatestExportsAsync(int customerId = 0, int count = 100);

    Task<ErpStatusUpdateResult> ApplyErpStatusAsync(int orderId, ErpOrderStatusWebhook update);
}

public enum ErpStatusUpdateResult 
{
    Updated,
    IgnoredOlder,
    NotFound,
    OrderNumberMismatch
}
