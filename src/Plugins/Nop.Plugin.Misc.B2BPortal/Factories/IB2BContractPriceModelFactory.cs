using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.B2BContractPrice;

namespace Nop.Plugin.Misc.B2BPortal.Factories;
public interface IB2BContractPriceModelFactory
{
    /// <summary>
    /// Prepare contract price search model (search panel + grid settings)
    /// </summary>
    /// <param name="searchModel">Contract price search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price search model
    /// </returns>
    Task<B2BContractPriceSearchModel> PrepareB2BContractPriceSearchModelAsync(B2BContractPriceSearchModel searchModel);

    /// <summary>
    /// Prepare paged contract price list model (one page of grid rows)
    /// </summary>
    /// <param name="searchModel">Contract price search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price list model
    /// </returns>
    Task<B2BContractPriceListModel> PrepareB2BContractPriceListModelAsync(B2BContractPriceSearchModel searchModel);

    /// <summary>
    /// Prepare contract price model
    /// </summary>
    /// <param name="model">Contract price model; pass null to build it from the entity</param>
    /// <param name="contractPrice">Contract price; null for a new one</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model (keeps posted values)</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price model
    /// </returns>
    Task<B2BContractPriceModel> PrepareB2BContractPriceModelAsync(B2BContractPriceModel model, B2BContractPrice contractPrice, bool excludeProperties = false);
}
