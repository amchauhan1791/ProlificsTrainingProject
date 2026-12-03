using Nop.Web.Framework.Models;

namespace Nop.Plugin.Misc.B2BPortal.Models.B2BCustomerAccounts;
public partial record B2BCustomerAccountModel : BaseNopEntityModel
{
    public string ErpAccountNumber { get; set; }

    public int CustomerId { get; set; }
    public string CustomerName { get; set; }
    public int StoreId { get; set; }
    public string StoreName { get; set; }

    public decimal CreditLimit { get; set; }

    public bool IsActive { get; set; }

    public DateTime? LastSyncedOnUtc { get; set; }
}
