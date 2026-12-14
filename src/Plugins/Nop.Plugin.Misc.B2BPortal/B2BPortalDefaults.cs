using Nop.Core.Caching;

namespace Nop.Plugin.Misc.B2BPortal;
public static class B2BPortalDefaults
{
    public static string SystemName = "Misc.B2BPortal";

    public static string LocalePrifix = "Plugins.Misc.B2BPortal";

    public static string ConfigurationPath = "Admin/B2BPortalAdmin/Configure";

    public static string PortalRouteName = "Plugin.Misc.B2BPortal.Portal";

    public static string CustomerAccountRouteName = "Plugin.Misc.B2BPortal.B2BCustomerAccount";

    public static string PortalRoutePattern = "b2b-portal";

    public static string CustomerAccountRoutePattern = "b2b-customer-account";

    public static string B2BNoticeRouteName = "Plugin.Misc.B2BPortal.B2BNotice";
    public static string B2BNoticeRoutePattern = "b2b-portal-notice";

    /// <summary>
    /// Gets a system name of 'registered' customer role
    /// </summary>
    public static string RegisteredRoleName => "Registered";

    /// <summary>
    /// Splits the comma-separated role system names stored in B2BPortalSettings.AllowedCustomerRoleSystemName
    /// </summary>
    public static IList<string> ParseRoleSystemNames(string value)
    {
        return (value ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
    }

    public static string AdminMenuSystemName = "Misc.B2BPortal.Menu";

    /// <summary>
    /// Day 3 - Credit limit for new accounts until the ERP sends the real value
    /// </summary>
    public static decimal DefaultCreditLimit => 5000;

    /// <summary>
    /// Day 3 - ERP account number format for new accounts
    /// </summary>
    public static string GetErpAccountNumber(int customerId) => $"HS-{customerId:D6}";

    public static (string Name, string Type, int Seconds) SyncTask =>
    ("B2B Portal: sync accounts with ERP", "Nop.Plugin.Misc.B2BPortal.Tasks.B2BAccountScheduleTask", 3600);

    public static (string Name, string Type, int Seconds) OrderExportTask =>
    ("B2B Portal: send order to ERP", "Nop.Plugin.Misc.B2BPortal.Tasks.SendOrdersToErpTask", 60);

    public static string NoticesPrefix => "Nop.plugins.b2bportal.notices.";

    public static CacheKey NoticesByStoreCacheKey => new("Nop.plugins.b2bportal.notices.bystore.{0}", NoticesPrefix);

    /// <summary>
    /// Day 6 - Short-term (per request) cache key of a customer's contract prices: {0} = customer id, {1} = store id
    /// </summary>
    public static CacheKey ContractPricesByCustomerCacheKey => new("Nop.plugins.b2bportal.contractprices.{0}-{1}");

    public static string PermissionName = "Admin area. PLugins. Manage B2B Portal";
    public static string PermissionSystemName = "ManageB2BPortal";
    public static string PermissionCategory = "Plugin";

    public static (string Name, string SystemName) BuyerRole => ("HSOP B2B Buyer", "HsopB2BBuyer");

    public static string AuthenticationScheme => "HsopSso";

    public static string CallbackPath => "/signin-hsop-sso";

    public static string ErrorCallbackKey => "hsopsso.errorcallback";

    public static string LoginRouteName => "Plugin.Misc.B2BPortal.Sso.Login";

    public static string LoginCallbackRouteName => "Plugin.Misc.B2BPortal.Sso.LoginCallback";

    /// <summary>
    /// Public demo identity provider (users alice/alice and bob/bob); replace with the HSOP IdP (e.g. Entra ID)
    /// </summary>
    public static string DemoAuthority => "https://demo.duendesoftware.com";

    //ERP integrations defaults
    public static string ApiKeyHeader => "X-Api-Key";

    public static int OrderExportMaxAttempts => 5;

    public static class Api
    {
        public static string OrderRouteName => "Plugin.Misc.B2BPortal.Api.Order";

        public static string OrderRoutePattern => "api/b2b/v1/orders/{nopOrderId:int}";

        public static string OrderStatusRouteName => "Plugin.Misc.B2BPortal.Api.OrderStatus";

        public static string OrderStatusRoutePattern => "api/b2b/v1/orders/{nopOrderId:int}/status";
    }

    public static class Search 
    {
        public static string DefaultIndexName => "hsop_products_dev";
        public static string ResultPrefix => "Nop.plugins.b2bportal.search.";
        public static CacheKey ResultsCacheKey => new("Nop.plugins.b2bportal.search.{0}.{1}.{2}", ResultPrefix) { CacheTime = 1 };

        public static (string Name, string Type, int Seconds) AlgoliaIndexTask =>
            ("B2B Portal: update search index", "Nop.Plugin.Misc.B2BPortal.Tasks.UpdateSearchIndexTask", 300);
    }

    /// <summary>
    /// Day 10 - Diagnostics (troubleshooting) constants
    /// </summary>
    public static class Diagnostics
    {
        /// <summary>
        /// The plugin's scheduled tasks, checked on the Diagnostics page
        /// </summary>
        public static (string Name, string Type, int Seconds)[] Tasks => new[] { SyncTask, OrderExportTask, Search.AlgoliaIndexTask };

        /// <summary>
        /// Every log message of the plugin starts with this text, so System > Log can filter on it
        /// </summary>
        public static string LogPrefix => "B2B Portal";

        /// <summary>
        /// Common start of all plugin cache keys in the static cache (notices, contract prices, search results)
        /// </summary>
        public static string CachePrefix => "Nop.plugins.b2bportal.";
    }
}
