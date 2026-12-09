using Nop.Plugin.Misc.B2BPortal.Models.ERP;

namespace Nop.Plugin.Misc.B2BPortal.Services.ERP;
public interface IErpClient
{
    Task<string> PingAsync();

    Task<IList<ErpCustomer>> GetCustomersAsync(DateTime? updatedSinceUtc = null);

    Task<ErpCustomer> GetCustomerAsync(string accountNumber);
    Task<ErpCreateOrderResponse> CreateOrderAsync(ErpCreateOrderRequest request);
}
