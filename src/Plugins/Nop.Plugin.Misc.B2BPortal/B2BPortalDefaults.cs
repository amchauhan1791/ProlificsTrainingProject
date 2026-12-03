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
}
