using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.B2BPortal;
public class B2BPortalSettings : ISettings
{
    public bool Enabled { get; set; }
    public string  PortalTitle{ get; set; }
    public string AllowCustomerRoleSystemName { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    public string ErpBaseUrl { get; set; }
}
