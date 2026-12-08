using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.B2BPortal;
public class B2BSsoSettings : ISettings
{
    /// <summary>
    /// Text of the button on the login page, e.g. "Sign in with HSOP SSO"
    /// </summary>
    public string ButtonText { get; set; }

    /// <summary>
    /// Base URL of the identity provider (issuer). {Authority}/.well-known/openid-configuration is the discovery document.
    /// Entra ID: https://login.microsoftonline.com/{tenant-id}/v2.0
    /// </summary>
    public string Authority { get; set; }

    /// <summary>
    /// Read from the discovery document when the admin saves the settings (or typed in by hand)
    /// </summary>
    public string AuthorizationEndpoint { get; set; }

    public string TokenEndpoint { get; set; }

    public string UserInfoEndpoint { get; set; }

    /// <summary>
    /// Client (application) id registered at the identity provider
    /// </summary>
    public string ClientId { get; set; }

    /// <summary>
    /// Client secret registered at the identity provider
    /// </summary>
    public string ClientSecret { get; set; }

    /// <summary>
    /// Space-separated scopes, e.g. "openid profile email"
    /// </summary>
    public string Scopes { get; set; }

    /// <summary>
    /// Auto-provisioning: customer role given to customers created on their first SSO login (empty = none)
    /// </summary>
    public string ProvisioningRoleSystemName { get; set; }
}
