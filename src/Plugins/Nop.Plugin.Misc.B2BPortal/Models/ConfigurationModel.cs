using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    public IList<string> AllowCustomerRoleSystemName { get; set; } = new List<string>();
    public bool AllowCustomerRoleSystemName_OverrideForStore { get; set; }
    public IList<SelectListItem> AvailableCustomerRoles { get; set; } = new List<SelectListItem>();

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.MinimumOrderAmount")]
    public decimal MinimumOrderAmount { get; set; }
    public bool MinimumOrderAmount_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.ErpBaseUrl")]
    public string ErpBaseUrl { get; set; }
    public bool ErpBaseUrl_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.ErpTimeoutSeconds")]
    public int ErpTimeoutSeconds { get; set; }
    public bool ErpTimeoutSeconds_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.ErpApiKey")]
    public string ErpApiKey { get; set; }
    public bool ErpApiKey_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.ErpRetryCount")]
    public int ErpRetryCount { get; set; }
    public bool ErpRetryCount_OverrideForStore { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Fields.WebhookApiKey")]
    public string WebhookApiKey { get; set; }
    public bool WebhookApiKey_OverrideForStore { get; set; }
}
