namespace Nop.Plugin.Misc.B2BPortal;
public static class B2BPortalDefaults
{
    public static string SystemName = "Misc.B2BPortal";

    public static string LocalePrifix = "Plugins.Misc.B2BPortal";

    public static string ConfigurationPath = "Admin/B2BPortalAdmin/Configure";

    public static string PortalRouteName = "Plugin.Misc.B2BPortal.Portal";

    public static string PortalRoutePattern = "b2b-portal";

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
}
