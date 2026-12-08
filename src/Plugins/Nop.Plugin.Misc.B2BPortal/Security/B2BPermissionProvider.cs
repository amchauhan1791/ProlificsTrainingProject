using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Security;
using Nop.Services.Security;

namespace Nop.Plugin.Misc.B2BPortal.Security;
public class B2BPermissionProvider : IPermissionProvider
{
    public static readonly PermissionRecord ManageB2BPortal = new()
    {
        Name = B2BPortalDefaults.PermissionName,
        SystemName = B2BPortalDefaults.PermissionSystemName,
        Category = B2BPortalDefaults.PermissionCategory,
    };
    public IEnumerable<PermissionRecord> GetPermissions()
    {
        return new[] { ManageB2BPortal };
    }

    public HashSet<(string systemRoleName, PermissionRecord[] permissions)> GetDefaultPermissions()
    {
        return new HashSet<(string, PermissionRecord[])>
        {
            (NopCustomerDefaults.AdministratorsRoleName, new[] { ManageB2BPortal}),
            (B2BPortalDefaults.BuyerRole.SystemName, new[]{ ManageB2BPortal})
        };
    }
}
