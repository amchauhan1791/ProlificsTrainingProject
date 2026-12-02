using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Models;
public record PortalModel
{
    public string PortalTitle { get; set; }

    public string WelcomeText { get; set; }

    public string AccountNumber { get; set; }

    public string StoreName { get; set; }

    public IList<string> CustomerRoles { get; set; } = new List<string>();

    public decimal MinimumOrderAmount { get; set; }

    public decimal CreditLimit { get; set; }
}
