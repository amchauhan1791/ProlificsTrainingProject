using Nop.Core;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public interface IB2BContractPriceService
{
    Task<decimal?> GetContractPriceAsync(int customerId, int productId, int storeId);

    Task<IPagedList<B2BContractPrice>> SearchContractPricesAsync(string customerEmail = null,
        string productKeywords = null,
        int storeId = 0,
        int pageIndex = 0,
        int pageSize = int.MaxValue);

    Task<B2BContractPrice> GetContractPriceByIdAsync(int contractPriceId);

    Task<B2BContractPrice> GetContractPriceByCustomerAndProductAsync(int customerId, int productId, int storeId);

    Task InsertContractPriceAsync(B2BContractPrice contractPrice);

    Task UpdateContractPriceAsync(B2BContractPrice contractPrice);

    Task DeleteContractPriceAsync(B2BContractPrice contractPrice);
}
