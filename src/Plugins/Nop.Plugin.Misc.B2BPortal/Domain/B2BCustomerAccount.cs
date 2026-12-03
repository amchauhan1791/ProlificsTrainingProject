using Nop.Core;

namespace Nop.Plugin.Misc.B2BPortal.Domain;
public class B2BCustomerAccount : BaseEntity
{
    public int CustomerId { get; set; }
    public int StoreId { get; set; }
    public string ERPAccountNumber { get; set; }
    public decimal CreditLimit { get; set; }
    public bool ISActive { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
    public DateTime LastSyncOnUtc { get; set; }
}
