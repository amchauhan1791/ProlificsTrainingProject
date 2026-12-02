using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.B2BPortal.Models;
public record ConfigurationModel : BaseNopModel
{
    public int ActiveStoreScopeConfiguration { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.Enabled")]
    public bool Enabled { get; set; }
    public bool Enabled_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.PortalTitle")]
    public string PortalTitle { get; set; }
    public bool PortalTitle_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.AllowCustomerRoleSystemName")]
    public string AllowCustomerRoleSystemName { get; set; }
    public bool AllowCustomerRoleSystemName_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.MinimumOrderAmount")]
    public decimal MinimumOrderAmount { get; set; }
    public bool MinimumOrderAmount_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.ErpBaseUrl")]
    public string ErpBaseUrl { get; set; }
    public bool ErpBaseUrl_OverrideForStore { get; set; }
}
