using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.B2BPortal.Models.B2BContractPrice;
public record B2BContractPriceSearchModel : BaseSearchModel
{
    #region Ctor

    public B2BContractPriceSearchModel()
    {
        AvailableStores = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.List.SearchCustomerEmail")]
    public string SearchCustomerEmail { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.List.SearchProduct")]
    public string SearchProduct { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.ContractPrices.List.SearchStore")]
    public int SearchStoreId { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    public bool HideStoresList { get; set; }

    #endregion
}
