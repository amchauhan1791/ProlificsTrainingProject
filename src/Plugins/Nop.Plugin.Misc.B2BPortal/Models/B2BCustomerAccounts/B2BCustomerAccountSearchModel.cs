using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.B2BPortal.Models.B2BCustomerAccounts;
public partial record B2BCustomerAccountSearchModel : BaseSearchModel
{
    public B2BCustomerAccountSearchModel()
    {
        AvailableStores = new List<SelectListItem>();
        AvailableActiveOptions = new List<SelectListItem>();
    }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.B2BCustomerAccount.Search.Fields.ERPAccountNumber")]
    public string ERPAccountNumber { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.B2BCustomerAccount.Search.Fields.CustomerName")]
    public string CustomerName { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.B2BCustomerAccount.Search.Fields.Store")]
    public int SelectedStoreId { get; set; }
    public IList<SelectListItem> AvailableStores { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.B2BCustomerAccount.Search.Fields.IsActive")]
    public int SelectedActiveId { get; set; }
    public IList<SelectListItem> AvailableActiveOptions { get; set; }

    public bool HideStoresList { get; set; }
}
