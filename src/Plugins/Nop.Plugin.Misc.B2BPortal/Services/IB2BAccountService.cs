using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Customers;
using Nop.Plugin.Misc.B2BPortal.Models;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public interface IB2BAccountService
{
    /// <summary>
    /// Checks whether the customer may open the B2B portal in the current store
    /// </summary>
    Task<bool> CanAccessPortalAsync(Customer customer);

    /// <summary>
    /// Builds the account summary shown on the portal page
    /// </summary>
    Task<PortalModel> GetAccountSummaryAsync(Customer customer);
}
