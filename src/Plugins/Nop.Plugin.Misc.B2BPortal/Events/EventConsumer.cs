using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Events;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Plugin.Misc.B2BPortal.Services.Search;
using Nop.Services.Events;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.B2BPortal.Events;
public class EventConsumer : 
    IConsumer<CustomerRegisteredEvent>,
    IConsumer<EntityInsertedEvent<B2BCustomerAccount>>,
    IConsumer<B2BAccountSyncedEvent>,
    IConsumer<OrderPlacedEvent>,
    IConsumer<EntityDeletedEvent<Product>>
{
    #region Fields
    protected readonly B2BPortalSettings _b2BPortalSettings;
    protected readonly IAlgoliaClient _algoliaClient;
    protected readonly IB2BSearchIndexService _searchIndexService;
    protected readonly IB2BCustomerAccountService _accountService;
    protected readonly IB2BErpOrderExportService _exportService;
    protected readonly ILogger _logger;
    #endregion

    #region Ctor
    public EventConsumer(B2BPortalSettings b2BPortalSettings,
        IAlgoliaClient algoliaClient,
        IB2BSearchIndexService searchIndexService,
        IB2BCustomerAccountService accountService,
        IB2BErpOrderExportService exportService,
        ILogger logger)
    {
        _algoliaClient = algoliaClient;
        _searchIndexService = searchIndexService;
        _b2BPortalSettings = b2BPortalSettings;
        _accountService = accountService;
        _exportService = exportService;
        _logger = logger;
    }
    #endregion

    #region Methods
    public async Task HandleEventAsync(CustomerRegisteredEvent eventMessage)
    {
        if (!_b2BPortalSettings.Enabled || eventMessage.Customer is null)
            return; 

        // Handle the CustomerRegisteredEvent here
        var customer = eventMessage.Customer;

        if (await _accountService.GetAccountByCustomerIdAsync(customer.Id, customer.RegisteredInStoreId) is not null)
            return; // Account already exists for this customer, no need to create a new one

        await _accountService.InsertAccountAsync(new B2BCustomerAccount
        {
            CustomerId = customer.Id,
            StoreId = customer.RegisteredInStoreId,
            ERPAccountNumber = B2BPortalDefaults.GetErpAccountNumber(customer.Id),
            CreditLimit = B2BPortalDefaults.DefaultCreditLimit,
            ISActive = true
        });
    }
    public async Task HandleEventAsync(EntityInsertedEvent<B2BCustomerAccount> eventMessage)
    {
        await _logger.InformationAsync($"New B2B Customer Account created: {eventMessage.Entity.ERPAccountNumber} for Customer ID: {eventMessage.Entity.CustomerId}");
    }

    public async Task HandleEventAsync(B2BAccountSyncedEvent eventMessage)
    {
        await _logger.InformationAsync($"B2B Portal: ERP sync finished. Created: {eventMessage.CreatedCount}, updated: {eventMessage.UpdatedCount}");
    }

    public async Task HandleEventAsync(OrderPlacedEvent eventMessage)
    {
        if (!_b2BPortalSettings.Enabled || eventMessage.Order is null)
            return;

        await _exportService.QueueOrderAsync(eventMessage.Order);
    }

    public async Task HandleEventAsync(EntityDeletedEvent<Product> eventMessage)
    {
        if (!_b2BPortalSettings.Enabled && !_algoliaClient.IsConfigured)
            return;

        try
        {
            await _searchIndexService.DeleteProductsAsync(new List<int> { eventMessage.Entity.Id });
        }
        catch (Exception ex)
        {
            //never break the admin's delete because the search service is down; the next incremental run removes it anyway
            await _logger.WarningAsync($"B2B Portal search: could not remove product {eventMessage.Entity.Id} from the index", ex);
        }
    }
    #endregion  
}
