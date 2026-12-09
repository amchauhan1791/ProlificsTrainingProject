using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Models.ERP;
public class ErpCustomer
{
    public string AccountNumber { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Company { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal Balance { get; set; }
    public decimal AvailableCredit { get; set; }
    public bool IsActive { get; set; }
    public DateTime UpdateOnUtc { get; set; }

}
