using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Services.Stores;

namespace Nop.Plugin.Misc.B2BPortal;

public class B2BPortalPlugin : BasePlugin, IMiscPlugin
{
    #region Fields
    protected readonly ILocalizationService _localizationService;
    protected readonly ISettingService _settingService;
    protected readonly IWebHelper _webHelper;
    #endregion

    #region Ctor
    public B2BPortalPlugin(ILocalizationService localizationService,
        ISettingService settingService,
        IWebHelper webHelper)
    {
        _localizationService = localizationService;
        _settingService = settingService;
        _webHelper = webHelper;
    }
    #endregion

    #region Utilities
    protected virtual async Task AddPluginLocaleResourceAsync()
    {
        var prifix = B2BPortalDefaults.LocalePrifix;

        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            [$"{prifix}.Menu"] = "B2B Portal",
            [$"{prifix}.Fields.Enabled"] = "Enabled",
            [$"{prifix}.Fields.Enabled.Hint"] = "Check to enabled the B2B portal page in this store.",
            [$"{prifix}.Fields.PortalTitle"] = "B2B Portal Title",
            [$"{prifix}.Fields.PortalTitle.Hint"] = "Heading show on portal page",
            [$"{prifix}.Fields.AllowCustomerRoleSystemName"] = "Allow customer roles",
            [$"{prifix}.Fields.AllowCustomerRoleSystemName.Hint"] = "System name of the customer roles that can open the portal (e.g Register)",
            [$"{prifix}.Fields.MinimumOrderAmount"] = "Minimum Order Amount",
            [$"{prifix}.Fields.MinimumOrderAmount.Hint"] = "Minimum order amount of B2B accounts",
            [$"{prifix}.Fields.ErpBaseUrl"] = "ERP Base URL",
            [$"{prifix}.Fields.ErpBaseUrl.Hint"] = "Base URL of the ERP API",
            [$"{prifix}.Portal.Welcome"] = "Welcome, {0}",
            [$"{prifix}.Portal.Account"] = "Account number",
            [$"{prifix}.Portal.Store"] = "Store",
            [$"{prifix}.Portal.Roles"] = "Customer roles",
            [$"{prifix}.Portal.MinimumOrder"] = "Minimum order amount",
            [$"{prifix}.Portal.CreditLimit"] = "Credit limit",
            [$"{prifix}.Portal.NoAccess"] = "Your account does not have access to the B2B portal.",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.All"] = "All",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.Active"] = "Active only",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.InActive"] = "InActive only",
            [$"{prifix}.B2BCustomerAccount.List.Fields.ErpAccountNumber"] = "Account No",
            [$"{prifix}.B2BCustomerAccount.List.Fields.CustomerName"] = "Customer",
            [$"{prifix}.B2BCustomerAccount.List.Fields.StoreName"] = "Store",
            [$"{prifix}.B2BCustomerAccount.List.Fields.CreditLimit"] = "Credit Limit",
            [$"{prifix}.B2BCustomerAccount.List.Fields.IsActive"] = "Active",
            [$"{prifix}.B2BCustomerAccount.Title"] = "B2B Customer Accounts",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.ERPAccountNumber"] = "ERP AccountNo",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.ERPAccountNumber.Hint"] = "Search by ERP Account number",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.CustomerName"] = "Customer Name",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.CustomerName.Hint"] = "Search by customer name",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.Store"] = "Store",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.Store.Hint"] = "Selected store data will be populate",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.IsActive"] = "IsActive",
            [$"{prifix}.B2BCustomerAccount.Search.Fields.IsActive.Hint"] = "Selected active/inactive data will load into table",
        });
    }
    #endregion

    #region Methods

    public override string GetConfigurationPageUrl()
    {
        return _webHelper.GetStoreLocation() + "Admin/B2BPortalAdmin/Configure";
    }

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new B2BPortalSettings
        {
            Enabled = true,
            PortalTitle = "HSOP B2B Portal",
            AllowCustomerRoleSystemName = NopCustomerDefaults.RegisteredRoleName,
            MinimumOrderAmount = 100,
            ErpBaseUrl = ""
        });

        await AddPluginLocaleResourceAsync();

        await base.InstallAsync();
    }

    public override async Task UpdateAsync(string currentVersion, string targetVersion)
    {
        await AddPluginLocaleResourceAsync();

        await base.UpdateAsync(currentVersion, targetVersion);
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<B2BPortalSettings>();
        await _localizationService.DeleteLocaleResourcesAsync(B2BPortalDefaults.LocalePrifix);

        await base.UninstallAsync();
    }
    #endregion
}
