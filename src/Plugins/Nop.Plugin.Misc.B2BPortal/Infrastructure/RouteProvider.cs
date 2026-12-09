using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Constraints;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Misc.B2BPortal.Infrastructure;
public class RouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        //public page: https://localhost:port/b2b-portal
        endpointRouteBuilder.MapControllerRoute(name: B2BPortalDefaults.PortalRouteName,
            pattern: B2BPortalDefaults.PortalRoutePattern,
            defaults: new { controller = "B2BPortal", action = "Index" });

        //public page: https://localhost:port/b2b-customer-account
        endpointRouteBuilder.MapControllerRoute(name: B2BPortalDefaults.CustomerAccountRouteName,
            pattern: B2BPortalDefaults.CustomerAccountRoutePattern,
            defaults: new { controller = "B2BPortalAdmin", action = "ListAccounts", area = AreaNames.ADMIN });

        //public page: https://localhost:port/b2b-customer-account
        endpointRouteBuilder.MapControllerRoute(name: B2BPortalDefaults.B2BNoticeRouteName,
            pattern: B2BPortalDefaults.B2BNoticeRoutePattern,
            defaults: new { controller = "B2BNoticeAdmin", action = "Index", area = AreaNames.ADMIN });

        endpointRouteBuilder.MapControllerRoute(name: B2BPortalDefaults.LoginRouteName,
            pattern: "b2b-sso/login",
            defaults: new { controller = "B2BSso", action = "Login" });

        endpointRouteBuilder.MapControllerRoute(name: B2BPortalDefaults.LoginCallbackRouteName,
            pattern: "b2b-sso/callback",
            defaults: new { controller = "B2BSso", action = "LoginCallback" });

        endpointRouteBuilder.MapControllerRoute(name: B2BPortalDefaults.Api.OrderRouteName,
            pattern: B2BPortalDefaults.Api.OrderRoutePattern,
            defaults: new { controller = "B2BApi", action = "GetOrder" },
            constraints: new { httpMethod = new HttpMethodRouteConstraint(HttpMethods.Get) });

        endpointRouteBuilder.MapControllerRoute(name: B2BPortalDefaults.Api.OrderStatusRouteName,
            pattern: B2BPortalDefaults.Api.OrderStatusRoutePattern,
            defaults: new { controller = "B2BApi", action = "UpdateOrderStatus" },
            constraints: new { httpMethod = new HttpMethodRouteConstraint(HttpMethods.Post) });
    }

    public int Priority => 0;
}
