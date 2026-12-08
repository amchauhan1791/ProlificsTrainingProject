using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Authentication.External;
using Nop.Services.Orders;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;

[AutoValidateAntiforgeryToken]
public class B2BSsoController : BasePluginController
{
    #region Fields
    protected readonly B2BSsoSettings _ssoSettings;
    protected readonly IAuthenticationPluginManager _authenticationPluginManager;
    protected readonly IExternalAuthenticationService _externalAuthenticationService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;
    #endregion

    #region Ctor

    public B2BSsoController(B2BSsoSettings ssoSettings,
        IAuthenticationPluginManager authenticationPluginManager,
        IExternalAuthenticationService externalAuthenticationService,
        IStoreContext storeContext,
        IWorkContext workContext)
    {
        _ssoSettings = ssoSettings;
        _authenticationPluginManager = authenticationPluginManager;
        _externalAuthenticationService = externalAuthenticationService;
        _storeContext = storeContext;
        _workContext = workContext;
    }

    #endregion

    #region Methods
    public async Task<IActionResult> Login(string returnUrl) 
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var customer = await _workContext.GetCurrentCustomerAsync();
        if (!await _authenticationPluginManager.IsPluginActiveAsync(B2BPortalDefaults.SystemName, customer, store.Id))
            throw new NopException("HSOP SSO is not active in this store");

        if (string.IsNullOrEmpty(_ssoSettings.ClientId) || string.IsNullOrEmpty(_ssoSettings.AuthorizationEndpoint))
            throw new NopException("HSOP SSO is not configured");

        var properties = new AuthenticationProperties
        {
            //where the OAuth handler sends the browser after /signin-hsop-sso succeeded
            RedirectUri = Url.RouteUrl(B2BPortalDefaults.LoginCallbackRouteName, new { returnUrl })
        };
        properties.SetString(B2BPortalDefaults.ErrorCallbackKey, Url.RouteUrl("Login", new { returnUrl }));

        return Challenge(properties, B2BPortalDefaults.AuthenticationScheme);
    }

    public async Task<IActionResult> LoginCallback(string returnUrl)
    {
        //the identity written to the external cookie by the OAuth handler
        var result = await HttpContext.AuthenticateAsync(B2BPortalDefaults.AuthenticationScheme);
        if (!result.Succeeded || !result.Principal.Claims.Any())
            return RedirectToRoute("Login");

        var principal = result.Principal;
        var parameters = new ExternalAuthenticationParameters
        {
            ProviderSystemName = B2BPortalDefaults.SystemName,
            AccessToken = await HttpContext.GetTokenAsync(B2BPortalDefaults.AuthenticationScheme, "access_token"),
            Email = principal.FindFirstValue(ClaimTypes.Email),
            //"sub" never changes for a user at the IdP: it is the key stored in [ExternalAuthenticationRecord]
            ExternalIdentifier = principal.FindFirstValue(ClaimTypes.NameIdentifier),
            ExternalDisplayIdentifier = principal.FindFirstValue(ClaimTypes.Name),
            Claims = principal.Claims.Select(claim => new ExternalAuthenticationClaim(claim.Type, claim.Value)).ToList()
        };

        //nopCommerce does the rest (find / link / auto-register, then sign in)
        return await _externalAuthenticationService.AuthenticateAsync(parameters, returnUrl);
    }
    #endregion

}
