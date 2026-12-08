using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Misc.B2BPortal.Components;
public class B2BSsoLoginViewComponent : NopViewComponent
{
    protected readonly B2BSsoSettings _ssoSettings;

    public B2BSsoLoginViewComponent(B2BSsoSettings ssoSettings)
    {
        _ssoSettings = ssoSettings;
    }

    public IViewComponentResult Invoke(string widgetZone, object additionalData)
    {
        var buttonText = string.IsNullOrEmpty(_ssoSettings.ButtonText) ? "Sign in with HSOP SSO" : _ssoSettings.ButtonText;

        return View("~/Plugins/Misc.B2BPortal/Views/Sso/LoginButton.cshtml", buttonText);
    }
}
