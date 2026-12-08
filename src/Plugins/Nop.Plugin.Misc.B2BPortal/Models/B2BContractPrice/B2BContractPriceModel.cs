using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.B2BPortal.Models.B2BContractPrice;
public record B2BContractPriceModel : BaseNopEntityModel
{
    #region Ctor

    public B2BContractPriceModel()
    {
        AvailableStores = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    public int CustomerId { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.Fields.CustomerEmail")]
    public string CustomerEmail { get; set; }

    public int ProductId { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.Fields.ProductSku")]
    public string ProductSku { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.Fields.Product")]
    public string ProductName { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.Fields.Store")]
    public int StoreId { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.Fields.Store")]
    public string StoreName { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.Fields.Price")]
    public decimal Price { get; set; }

    /// <summary>
    /// Normal product price, shown next to the contract price for comparison (read-only)
    /// </summary>
    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.Fields.ProductPrice")]
    public decimal ProductPrice { get; set; }

    #endregion
}
