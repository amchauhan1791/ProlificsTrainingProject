using Microsoft.AspNetCore.Routing;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.ScheduleTasks;
using Nop.Plugin.Misc.B2BPortal.Components;
using Nop.Plugin.Misc.B2BPortal.Security;
using Nop.Plugin.Misc.B2BPortal.Services.Search;
using Nop.Services.Authentication.External;
using Nop.Services.Catalog;
using Nop.Services.Cms;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Services.ScheduleTasks;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Web.Framework;
using Nop.Web.Framework.Infrastructure;
using Nop.Web.Framework.Menu;

namespace Nop.Plugin.Misc.B2BPortal;

public class B2BPortalPlugin : BasePlugin, IMiscPlugin, IAdminMenuPlugin, IWidgetPlugin, IExternalAuthenticationMethod, ISearchProvider
{
    #region Fields
    protected readonly IB2BSearchService _searchService;
    protected readonly ICustomerService _customerService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IPermissionService _permissionService;
    protected readonly IScheduleTaskService _scheduleTaskService;
    protected readonly ISettingService _settingService;
    protected readonly IWebHelper _webHelper;
    #endregion

    #region Ctor
    public B2BPortalPlugin(IB2BSearchService searchService,
        ICustomerService customerService,
        ILocalizationService localizationService,
        IPermissionService permissionService,
        IScheduleTaskService scheduleTaskService,
        ISettingService settingService,
        IWebHelper webHelper)
    {
        _searchService = searchService;
        _customerService = customerService;
        _localizationService = localizationService;
        _permissionService = permissionService;
        _scheduleTaskService = scheduleTaskService;
        _settingService = settingService;
        _webHelper = webHelper;
    }
    #endregion

    #region Utilities
    protected virtual async Task AddPluginLocaleResourceAsync()
    {
        var prefix = B2BPortalDefaults.LocalePrifix;

        await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
        {
            [$"{prefix}.Menu"] = "B2B Portal",
            [$"{prefix}.Fields.Enabled"] = "Enabled",
            [$"{prefix}.Fields.Enabled.Hint"] = "Check to enabled the B2B portal page in this store.",
            [$"{prefix}.Fields.PortalTitle"] = "B2B Portal Title",
            [$"{prefix}.Fields.PortalTitle.Hint"] = "Heading show on portal page",
            [$"{prefix}.Fields.AllowCustomerRoleSystemName"] = "Allow customer roles",
            [$"{prefix}.Fields.AllowCustomerRoleSystemName.Hint"] = "System name of the customer roles that can open the portal (e.g Register)",
            [$"{prefix}.Fields.MinimumOrderAmount"] = "Minimum Order Amount",
            [$"{prefix}.Fields.MinimumOrderAmount.Hint"] = "Minimum order amount of B2B accounts",
            [$"{prefix}.Fields.ErpBaseUrl"] = "ERP Base URL",
            [$"{prefix}.Fields.ErpBaseUrl.Hint"] = "Base URL of the ERP API",
            [$"{prefix}.Portal.Welcome"] = "Welcome, {0}",
            [$"{prefix}.Portal.Account"] = "Account number",
            [$"{prefix}.Portal.Store"] = "Store",
            [$"{prefix}.Portal.Roles"] = "Customer roles",
            [$"{prefix}.Portal.MinimumOrder"] = "Minimum order amount",
            [$"{prefix}.Portal.CreditLimit"] = "Credit limit",
            [$"{prefix}.Portal.NoAccess"] = "Your account does not have access to the B2B portal.",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.All"] = "All",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.Active"] = "Active only",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.InActive"] = "InActive only",
            [$"{prefix}.B2BCustomerAccount.List.Fields.ErpAccountNumber"] = "Account No",
            [$"{prefix}.B2BCustomerAccount.List.Fields.CustomerName"] = "Customer",
            [$"{prefix}.B2BCustomerAccount.List.Fields.StoreName"] = "Store",
            [$"{prefix}.B2BCustomerAccount.List.Fields.CreditLimit"] = "Credit Limit",
            [$"{prefix}.B2BCustomerAccount.List.Fields.IsActive"] = "Active",
            [$"{prefix}.B2BCustomerAccount.Title"] = "B2B Customer Accounts",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.ERPAccountNumber"] = "ERP AccountNo",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.ERPAccountNumber.Hint"] = "Search by ERP Account number",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.CustomerName"] = "Customer Name",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.CustomerName.Hint"] = "Search by customer name",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.Store"] = "Store",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.Store.Hint"] = "Selected store data will be populate",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.IsActive"] = "IsActive",
            [$"{prefix}.B2BCustomerAccount.Search.Fields.IsActive.Hint"] = "Selected active/inactive data will load into table",
            [$"{prefix}.B2BCustomerAccount.SyncNow"] = "Sync Now",
            [$"{prefix}.B2BCustomerAccount.SyncNow.Success"] = "Sync completed successfully",
            [$"{prefix}.B2BCustomerAccount.SyncNow.Error"] = "Sync failed. Please check the logs for more details.",

            [$"{prefix}.Menu.Configure"] = "Configuration",
            [$"{prefix}.Menu.B2BCustomerAccount"] = "Customer accounts",

            [$"{prefix}.Menu.Notices"] = "Portal notices",
            [$"{prefix}.Notices"] = "Portal notices",
            [$"{prefix}.Notices.AddNew"] = "Add new notice",
            [$"{prefix}.Notices.Edit"] = "Edit notice",
            [$"{prefix}.Notices.Fields.Title"] = "Title",
            [$"{prefix}.Notices.Fields.Title.Hint"] = "Heading of the notice on the portal page.",
            [$"{prefix}.Notices.Fields.Title.Required"] = "Title is required.",
            [$"{prefix}.Notices.Fields.Body"] = "Text",
            [$"{prefix}.Notices.Fields.Body.Hint"] = "Text of the notice.",
            [$"{prefix}.Notices.Fields.IsActive"] = "Active",
            [$"{prefix}.Notices.Fields.IsActive.Hint"] = "Only active notices are shown.",
            [$"{prefix}.Notices.Fields.DisplayOrder"] = "Display order",
            [$"{prefix}.Notices.Fields.DisplayOrder.Hint"] = "Lower numbers are shown first.",
            [$"{prefix}.Notices.Fields.LimitedToStores"] = "Limited to stores",
            [$"{prefix}.Notices.Fields.LimitedToStores.Hint"] = "Select the stores that show this notice. Leave empty to show it in all stores.",
            [$"{prefix}.Portal.Notices"] = "Notices",
            [$"{prefix}.Notices.BackToList"] = "back to notice list",
            [$"{prefix}.Notices.Info"] = "Notice info",
            [$"{prefix}.Notices.Added"] = "The new notice has been added successfully.",
            [$"{prefix}.Notices.Updated"] = "The notice has been updated successfully.",
            [$"{prefix}.Notices.Deleted"] = "The notice has been deleted successfully.",
            [$"{prefix}.Notices.Fields.CreatedOn"] = "Created on",
            [$"{prefix}.Notices.Fields.CreatedOn.Hint"] = "Date and time the notice was created.",
            [$"{prefix}.Notices.List.SearchKeywords"] = "Search keywords",
            [$"{prefix}.Notices.List.SearchKeywords.Hint"] = "Search by title or text (or part of it).",
            [$"{prefix}.Notices.List.SearchStore"] = "Store",
            [$"{prefix}.Notices.List.SearchStore.Hint"] = "Search by store: notices for all stores plus notices limited to this store.",
            [$"{prefix}.Notices.List.SearchIsActive"] = "Active",
            [$"{prefix}.Notices.List.SearchIsActive.Hint"] = "Search by notice status.",
            [$"{prefix}.Notices.List.SearchIsActive.All"] = "All",
            [$"{prefix}.Notices.List.SearchIsActive.ActiveOnly"] = "Active only",
            [$"{prefix}.Notices.List.SearchIsActive.InactiveOnly"] = "Inactive only",
            [$"{prefix}.Widget.HeaderLink"] = "B2B Portal",

            //Day 6
            [$"{prefix}.Menu.ContractPrices"] = "Contract prices",
            [$"{prefix}.ContractPrices"] = "Contract prices",
            [$"{prefix}.ContractPrices.AddNew"] = "Add contract price",
            [$"{prefix}.ContractPrices.Empty"] = "No contract prices yet.",
            [$"{prefix}.ContractPrices.CustomerNotFound"] = "No customer found with this email.",
            [$"{prefix}.ContractPrices.ProductNotFound"] = "No product found with this SKU.",
            [$"{prefix}.ContractPrices.PriceNegative"] = "The price cannot be negative.",
            [$"{prefix}.ContractPrices.Fields.CustomerEmail"] = "Customer email",
            [$"{prefix}.ContractPrices.Fields.CustomerEmail.Hint"] = "Email of the customer who gets the contract price.",
            [$"{prefix}.ContractPrices.Fields.ProductSku"] = "Product SKU",
            [$"{prefix}.ContractPrices.Fields.ProductSku.Hint"] = "SKU of the product.",
            [$"{prefix}.ContractPrices.Fields.Store"] = "Store",
            [$"{prefix}.ContractPrices.Fields.Store.Hint"] = "Store where the price applies. All stores, or one store (wins over all stores).",
            [$"{prefix}.ContractPrices.Fields.Price"] = "Contract price",
            [$"{prefix}.ContractPrices.Fields.Price.Hint"] = "Final unit price for this customer (tier prices and discounts are not applied on top).",
            [$"{prefix}.ContractPrices.Fields.ProductPrice"] = "Normal price",

            //Day 6 (1.52) - contract price admin pages in the nopCommerce standard (search panel, grid, create/edit cards).
            //Existing installs get them from UpdateAsync (plugin.json Version 1.51 -> 1.52)
            [$"{prefix}.ContractPrices.Edit"] = "Edit contract price",
            [$"{prefix}.ContractPrices.BackToList"] = "back to contract price list",
            [$"{prefix}.ContractPrices.Info"] = "Contract price info",
            [$"{prefix}.ContractPrices.AllStores"] = "All stores",
            [$"{prefix}.ContractPrices.Added"] = "The new contract price has been added successfully.",
            [$"{prefix}.ContractPrices.Updated"] = "The contract price has been updated successfully.",
            [$"{prefix}.ContractPrices.Deleted"] = "The contract price has been deleted successfully.",
            [$"{prefix}.ContractPrices.Duplicate"] = "This customer already has a contract price for this product in this store.",
            [$"{prefix}.ContractPrices.Fields.CustomerEmail.Required"] = "Customer email is required.",
            [$"{prefix}.ContractPrices.Fields.ProductSku.Required"] = "Product SKU is required.",
            [$"{prefix}.ContractPrices.Fields.Product"] = "Product",
            [$"{prefix}.ContractPrices.Fields.Product.Hint"] = "Product that has the contract price.",
            [$"{prefix}.ContractPrices.Fields.ProductPrice.Hint"] = "Normal product price, for comparison.",
            [$"{prefix}.ContractPrices.List.SearchCustomerEmail"] = "Customer email",
            [$"{prefix}.ContractPrices.List.SearchCustomerEmail.Hint"] = "Search by customer email (or part of it).",
            [$"{prefix}.ContractPrices.List.SearchProduct"] = "Product",
            [$"{prefix}.ContractPrices.List.SearchProduct.Hint"] = "Search by product name or SKU (or part of it).",
            [$"{prefix}.ContractPrices.List.SearchStore"] = "Store",
            [$"{prefix}.ContractPrices.List.SearchStore.Hint"] = "Search by store: prices for all stores plus prices of this store.",

            //ERP integration related local resources
            [$"{prefix}.Fields.ErpBaseUrl.Hint"] = "Base URL of the ERP API, e.g. http://localhost:5050/ (HSOP Mock ERP).",
            [$"{prefix}.Fields.ErpApiKey"] = "ERP API key",
            [$"{prefix}.Fields.ErpApiKey.Hint"] = "Sent as the X-Api-Key header on every call to the ERP.",
            [$"{prefix}.Fields.ErpTimeoutSeconds"] = "ERP timeout (seconds)",
            [$"{prefix}.Fields.ErpTimeoutSeconds.Hint"] = "An ERP call is given up after this many seconds.",
            [$"{prefix}.Fields.ErpRetryCount"] = "ERP retries",
            [$"{prefix}.Fields.ErpRetryCount.Hint"] = "Extra attempts for timeouts and server errors (5xx), with a 1 s, 2 s, 4 s... pause.",
            [$"{prefix}.Fields.WebhookApiKey"] = "Webhook API key",
            [$"{prefix}.Fields.WebhookApiKey.Hint"] = "Key the ERP must send (X-Api-Key) when it calls api/b2b/v1/... Empty = the API is switched off.",
            [$"{prefix}.Erp.Settings"] = "ERP integration (all stores)",
            [$"{prefix}.Erp.TestConnection"] = "Test ERP connection",
            [$"{prefix}.Erp.TestOk"] = "The ERP answered: {0}. {1} customer account(s) available.",
            [$"{prefix}.Erp.TestFailed"] = "The ERP could not be reached: {0}",
            [$"{prefix}.Accounts.SyncFailed"] = "Sync failed: {0}",
            [$"{prefix}.Menu.ErpOrders"] = "ERP orders",
            [$"{prefix}.ErpOrders"] = "ERP orders",
            [$"{prefix}.ErpOrders.Empty"] = "No orders queued for the ERP yet. Place an order as a B2B customer, or queue an existing order.",
            [$"{prefix}.ErpOrders.SendNow"] = "Send pending now",
            [$"{prefix}.ErpOrders.SendResult"] = "Sent: {0}, failed: {1}, waiting for retry: {2}.",
            [$"{prefix}.ErpOrders.Retry"] = "Retry",
            [$"{prefix}.ErpOrders.Queue"] = "Queue order",
            [$"{prefix}.ErpOrders.OrderId"] = "Order id",
            [$"{prefix}.ErpOrders.OrderNotFound"] = "No order with this id.",
            [$"{prefix}.ErpOrders.NotB2B"] = "The customer of this order has no active B2B account: nothing to send.",
            [$"{prefix}.ErpOrders.Fields.Order"] = "Order",
            [$"{prefix}.ErpOrders.Fields.Export"] = "Export",
            [$"{prefix}.ErpOrders.Fields.Attempts"] = "Attempts",
            [$"{prefix}.ErpOrders.Fields.NextAttempt"] = "Next attempt",
            [$"{prefix}.ErpOrders.Fields.ErpOrderNumber"] = "ERP order",
            [$"{prefix}.ErpOrders.Fields.ErpStatus"] = "ERP status",
            [$"{prefix}.ErpOrders.Fields.LastError"] = "Last error",
            [$"{prefix}.Portal.AvailableCredit"] = "Available credit (live from ERP)",
            [$"{prefix}.Portal.ErpUnavailable"] = "Not available right now",
            [$"{prefix}.Portal.ErpOrders"] = "Your orders in the ERP",

            //Day 9
            [$"{prefix}.Menu.Search"] = "Search (Algolia)",
            [$"{prefix}.Search"] = "Catalog search (Algolia)",
            [$"{prefix}.Search.Instructions"] = "<p>1. Create a free application at <b>algolia.com</b> and copy the application id, the <b>search-only</b> key and the <b>admin</b> key (Settings &gt; API Keys).<br />2. Enter them below with an index name for this environment and save.<br />3. Click \"Rebuild index\". After that the scheduled task \"B2B Portal: update search index\" sends changed products every 5 minutes.<br />4. Click \"Use as search provider\" (same as Local plugins &gt; Edit &gt; Is enabled). The store search then asks Algolia; if Algolia fails, nopCommerce falls back to its SQL search.</p><p>Every record carries the store ids and customer role ids that may see the product, so results follow store mapping and ACL.</p>",
            [$"{prefix}.Search.Status"] = "Status",
            [$"{prefix}.Search.Settings"] = "Algolia settings (all stores)",
            [$"{prefix}.Search.ActiveProvider"] = "Store search uses Algolia",
            [$"{prefix}.Search.Active"] = "Active",
            [$"{prefix}.Search.NotActive"] = "Not active (nopCommerce SQL search)",
            [$"{prefix}.Search.Activate"] = "Use as search provider",
            [$"{prefix}.Search.Deactivate"] = "Switch back to the standard search",
            [$"{prefix}.Search.Activated"] = "Algolia is now the active search provider.",
            [$"{prefix}.Search.Deactivated"] = "The standard nopCommerce search is active again.",
            [$"{prefix}.Search.LastIndexed"] = "Last indexed",
            [$"{prefix}.Search.NeverIndexed"] = "Never",
            [$"{prefix}.Search.Rebuild"] = "Rebuild index",
            [$"{prefix}.Search.Rebuilt"] = "Index rebuilt: {0} product(s).",
            [$"{prefix}.Search.RebuildFailed"] = "Rebuild failed: {0}",
            [$"{prefix}.Search.Fields.ApplicationId"] = "Application ID",
            [$"{prefix}.Search.Fields.ApplicationId.Hint"] = "Algolia application id (Settings > API Keys).",
            [$"{prefix}.Search.Fields.SearchApiKey"] = "Search-only API key",
            [$"{prefix}.Search.Fields.SearchApiKey.Hint"] = "Used for queries. It can only search, so it is safe in a browser.",
            [$"{prefix}.Search.Fields.AdminApiKey"] = "Admin API key",
            [$"{prefix}.Search.Fields.AdminApiKey.Hint"] = "Used for indexing only. Keep it on the server.",
            [$"{prefix}.Search.Fields.IndexName"] = "Index name",
            [$"{prefix}.Search.Fields.IndexName.Hint"] = "One index per environment, e.g. hsop_products_dev, hsop_products_prod.",
            [$"{prefix}.Search.Fields.HostOverride"] = "Host override (testing)",
            [$"{prefix}.Search.Fields.HostOverride.Hint"] = "Leave empty. Only for a local stub that mimics the Algolia API, e.g. http://localhost:5060",
            [$"{prefix}.Search.Fields.SearchTimeoutMilliseconds"] = "Search timeout (ms)",
            [$"{prefix}.Search.Fields.SearchTimeoutMilliseconds.Hint"] = "After this time the search falls back to the standard nopCommerce search.",
            [$"{prefix}.Search.Fields.MaxHits"] = "Maximum results",
            [$"{prefix}.Search.Fields.MaxHits.Hint"] = "Product ids returned per search (1-1000).",
            [$"{prefix}.Search.Test"] = "Test search",
            [$"{prefix}.Search.Test.Keywords"] = "Keywords",
            [$"{prefix}.Search.Test.Keywords.Hint"] = "Text to search for.",
            [$"{prefix}.Search.Test.Store"] = "As store",
            [$"{prefix}.Search.Test.Store.Hint"] = "Store the shopper is in.",
            [$"{prefix}.Search.Test.CustomerEmail"] = "As customer (email)",
            [$"{prefix}.Search.Test.CustomerEmail.Hint"] = "The roles of this customer are used in the filter. Empty = a guest.",
            [$"{prefix}.Search.Test.Run"] = "Search",
            [$"{prefix}.Search.Test.Filters"] = "Filter sent to Algolia",
            [$"{prefix}.Search.Test.NoResults"] = "No products found.",
            [$"{prefix}.Search.Test.CustomerNotFound"] = "No customer found with this email.",

            //Day 10
            [$"{prefix}.Menu.Diagnostics"] = "Diagnostics",
            [$"{prefix}.Diagnostics"] = "B2B Portal diagnostics",
            [$"{prefix}.Diagnostics.Instructions"] = "<p>Health checks of the B2B Portal: settings, scheduled tasks, the ERP outbox and the log of the last 24 hours. Every warning or error says where to look next. The page only reads data; the buttons are the only actions.</p>",
            [$"{prefix}.Diagnostics.Summary"] = "{0} error(s), {1} warning(s). Checked on {2}.",
            [$"{prefix}.Diagnostics.Refresh"] = "Run checks",
            [$"{prefix}.Diagnostics.TestConnections"] = "Test connections",
            [$"{prefix}.Diagnostics.ConnectionsNotTested"] = "ERP and Algolia were not called. Click \"Test connections\" to call them from this server.",
            [$"{prefix}.Diagnostics.ClearCache"] = "Clear plugin cache",
            [$"{prefix}.Diagnostics.CacheCleared"] = "The plugin cache was cleared on this server.",
            [$"{prefix}.Diagnostics.Repair"] = "Repair",
            [$"{prefix}.Diagnostics.TaskRepaired"] = "The task run times were reset. The task runs on its next trigger (or use Run now in System > Schedule tasks).",
            [$"{prefix}.Diagnostics.TaskNotFound"] = "Only the B2B Portal tasks can be repaired here."
        });
    }

    protected virtual async Task EnsureScheduleTaskAsync() 
    {
        foreach (var (name, type, seconds) in new[] { B2BPortalDefaults.SyncTask, B2BPortalDefaults.OrderExportTask, B2BPortalDefaults.Search.AlgoliaIndexTask })
        {
            if (await _scheduleTaskService.GetTaskByTypeAsync(type) is not null)
                continue;

            await _scheduleTaskService.InsertTaskAsync(new ScheduleTask
            {
                Name = name,
                Type = type,
                Seconds = seconds,
                Enabled = true,
                LastEnabledUtc = DateTime.UtcNow,
                StopOnError = false
            });
        }
    }

    protected virtual async Task InstallCustomPermissionAsync() 
    {
        //insert customer permission
        await _permissionService.InstallPermissionsAsync(new B2BPermissionProvider());

        //insert custom customerRole
        if (await _customerService.GetCustomerRoleBySystemNameAsync(B2BPortalDefaults.BuyerRole.SystemName) is null)
        {
            await _customerService.InsertCustomerRoleAsync(new CustomerRole
            {
                Name = B2BPortalDefaults.BuyerRole.Name,
                SystemName = B2BPortalDefaults.BuyerRole.SystemName,
                Active = true,
                IsSystemRole = false
            });
        }
    }

    protected virtual async Task InstallSsoSettingsAsync() 
    {
        //SSO defaults point to the public demo identity provider
        var ssoSettings = await _settingService.LoadSettingAsync<B2BSsoSettings>();
        if (string.IsNullOrEmpty(ssoSettings.Authority))
        {
            var authority = B2BPortalDefaults.DemoAuthority;
            await _settingService.SaveSettingAsync(new B2BSsoSettings
            {
                ButtonText = "Sign in with HSOP SSO",
                Authority = authority,
                AuthorizationEndpoint = $"{authority}/connect/authorize",
                TokenEndpoint = $"{authority}/connect/token",
                UserInfoEndpoint = $"{authority}/connect/userinfo",
                ClientId = "interactive.confidential",
                ClientSecret = "secret",
                Scopes = "openid profile email",
                ProvisioningRoleSystemName = B2BPortalDefaults.BuyerRole.SystemName
            });
        }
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
            ErpBaseUrl = "http://localhost:5050/",
            ErpApiKey = "hsop_demo-key",
            ErpTimeoutSeconds = 10,
            ErpRetryCount = 2
        });

        await AddPluginLocaleResourceAsync();
        await EnsureScheduleTaskAsync();
        await InstallCustomPermissionAsync();
        await InstallSsoSettingsAsync();

        await base.InstallAsync();
    }

    public override async Task UpdateAsync(string currentVersion, string targetVersion)
    {
        await AddPluginLocaleResourceAsync();

        await EnsureScheduleTaskAsync();

        await InstallCustomPermissionAsync();

        await InstallSsoSettingsAsync();

        await base.UpdateAsync(currentVersion, targetVersion);
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<B2BPortalSettings>();
        await _localizationService.DeleteLocaleResourcesAsync(B2BPortalDefaults.LocalePrifix);

        //removing the customer permissions we added at installation time
        await _permissionService.UninstallPermissionsAsync(new B2BPermissionProvider());
        
        //removing the custom customer roles
        var customerRole = await _customerService.GetCustomerRoleBySystemNameAsync(B2BPortalDefaults.BuyerRole.SystemName);
        await _customerService.DeleteCustomerRoleAsync(customerRole);

        //Deleting the custom schedule task
        var task = await _scheduleTaskService.GetTaskByTypeAsync(B2BPortalDefaults.SyncTask.Type);
        if (task is not null)
            await _scheduleTaskService.DeleteTaskAsync(task);

        //Deleting the custom schedule task
        var searchTask = await _scheduleTaskService.GetTaskByTypeAsync(B2BPortalDefaults.Search.AlgoliaIndexTask.Type);
        if (searchTask is not null)
            await _scheduleTaskService.DeleteTaskAsync(task);


        await base.UninstallAsync();
    }

    public async Task ManageSiteMapAsync(SiteMapNode rootNode)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManagePlugins))
            return;

        var pluginNode = rootNode.ChildNodes.FirstOrDefault(x => x.SystemName == "Third party plugins");
        if (pluginNode is null)
            return;

        pluginNode.ChildNodes.Add(new SiteMapNode
        {
            SystemName = B2BPortalDefaults.AdminMenuSystemName,
            Title = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.Menu"),
            Visible = true,
            IconClass = "fa fa-briefcase",
            ChildNodes = new List<SiteMapNode>
            {
                new SiteMapNode
                {
                    SystemName = $"{B2BPortalDefaults.AdminMenuSystemName}.Configure",
                    Title = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.Menu.Configure"),
                    ControllerName = "B2BPortalAdmin",
                    ActionName = "Configure",
                    IconClass = "far fa-circle",
                    Visible = true,
                    RouteValues = new RouteValueDictionary { { "area", AreaNames.ADMIN } }
                },
                new SiteMapNode
                {
                    SystemName = $"{B2BPortalDefaults.AdminMenuSystemName}.CustomerAccounts",
                    Title = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.Menu.B2BCustomerAccount"),
                    ControllerName = "B2BPortalAdmin",
                    ActionName = "ListAccounts",
                    Visible = true,
                    IconClass = "fa fa-users",
                    RouteValues = new RouteValueDictionary { { "area", AreaNames.ADMIN } }
                },
                new SiteMapNode
                {
                    SystemName = $"{B2BPortalDefaults.AdminMenuSystemName}.Notices",
                    Title = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.Menu.Notices"),
                    ControllerName = "B2BNoticeAdmin",
                    ActionName = "List",
                    Visible = true,
                    IconClass = "fa fa-bullhorn",
                    RouteValues = new RouteValueDictionary { { "area", AreaNames.ADMIN } }
                },
                new SiteMapNode
                {
                    SystemName = $"{B2BPortalDefaults.AdminMenuSystemName}.ContractPrices",
                    Title = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.Menu.ContractPrices"),
                    ControllerName = "B2BContractPriceAdmin",
                    ActionName = "Index",
                    Visible = true,
                    IconClass = "fa fa-bullhorn",
                    RouteValues = new RouteValueDictionary { { "area", AreaNames.ADMIN } }
                },
                new()
                {
                    SystemName = $"{B2BPortalDefaults.AdminMenuSystemName}.Search",
                    Title = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.Menu.Search"),
                    ControllerName = "B2BSearchAdmin",
                    ActionName = "Configure",
                    IconClass = "far fa-circle",
                    Visible = true,
                    RouteValues = new RouteValueDictionary { { "area", AreaNames.ADMIN } }
                },
                new()
                {
                    SystemName = $"{B2BPortalDefaults.AdminMenuSystemName}.Diagnostics",
                    Title = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.Menu.Diagnostics"),
                    ControllerName = "B2BDiagnosticsAdmin",
                    ActionName = "Index",
                    IconClass = "fas fa-stethoscope",
                    Visible = true,
                    RouteValues = new RouteValueDictionary { { "area", AreaNames.ADMIN } }
                },
            }
        });
    }

    #region IWidgetPlugin implementation
    public Task<IList<string>> GetWidgetZonesAsync() 
    {
        return Task.FromResult<IList<string>>(new List<string> { PublicWidgetZones.HeaderLinksBefore, PublicWidgetZones.HomepageTop });
    }

    public Type GetPublicViewComponent()
    {
        return typeof(B2BSsoLoginViewComponent);
    }
    public Type GetWidgetViewComponent(string widgetZone) 
    {
        return typeof(B2BPortalWidgetViewComponent);
    }
    public bool HideInWidgetList => false;
    #endregion

    #endregion
    #region Search provider (Day 9)

    /// <summary>
    /// Called by ProductService.SearchProductsAsync when keywords are entered in the public store and this plugin is the
    /// active search provider (CatalogSettings.ActiveSearchProviderSystemName). Return product ids, best match first:
    /// with "Position" sorting nopCommerce keeps this order. Store mapping, ACL, published, price and category filters
    /// are still applied by nopCommerce afterwards. Throwing makes nopCommerce run its own SQL search
    /// (CatalogSettings.UseStandardSearchWhenSearchProviderThrowsException). Admin searches (showHidden) never come here.
    /// </summary>
    public Task<List<int>> SearchProductsAsync(string keywords, bool isLocalized)
    {
        return _searchService.SearchForCurrentCustomerAsync(keywords, isLocalized);
    }

    #endregion
}
