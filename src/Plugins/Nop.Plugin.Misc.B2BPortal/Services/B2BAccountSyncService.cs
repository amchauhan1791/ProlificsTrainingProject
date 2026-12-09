using Nop.Core.Events;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Events;
using Nop.Plugin.Misc.B2BPortal.Models.ERP;
using Nop.Plugin.Misc.B2BPortal.Services.ERP;
using Nop.Services.Customers;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public class B2BAccountSyncService : IB2BAccountSyncService
{
    #region Fields

    protected readonly IB2BCustomerAccountService _accountService;
    protected readonly ICustomerService _customerService;
    protected readonly IErpClient _erpClient;
    protected readonly IEventPublisher _eventPublisher;
    protected readonly ILogger _logger;

    #endregion

    #region Ctor

    public B2BAccountSyncService(IB2BCustomerAccountService accountService,
        ICustomerService customerService,
        IErpClient erpClient,
        IEventPublisher eventPublisher,
        ILogger logger)
    {
        _accountService = accountService;
        _customerService = customerService;
        _erpClient = erpClient;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    #endregion
    public async Task<(int Created, int Updated)> SyncAsync()
    {
        var created = 0;
        var updated = 0;

        var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(B2BPortalDefaults.RegisteredRoleName);
        if (registeredRole is not null)
        {
            var customers = await _customerService.GetAllCustomersAsync(customerRoleIds: new[] { registeredRole.Id });
            foreach (var customer in customers)
            {
                if (await _accountService.GetAccountByCustomerIdAsync(customer.Id, customer.RegisteredInStoreId) is not null)
                    continue;

                await _accountService.InsertAccountAsync(new B2BCustomerAccount
                {
                    CustomerId = customer.Id,
                    StoreId = customer.RegisteredInStoreId,
                    ERPAccountNumber = B2BPortalDefaults.GetErpAccountNumber(customer.Id),
                    CreditLimit = B2BPortalDefaults.DefaultCreditLimit,
                    ISActive = true
                });
                created++;
            }
        }

        //var accounts = await _accountService.GetAllAccountsAsync(activeOnly: true);
        var erpCustomers = (await _erpClient.GetCustomersAsync())
            .Where(erp => !string.IsNullOrEmpty(erp.AccountNumber))
            .ToDictionary(x => x.AccountNumber, StringComparer.OrdinalIgnoreCase);

        var unknown = new List<string>();
        foreach (var account in (await _accountService.GetAllAccountsAsync()))
        {
            if (!erpCustomers.TryGetValue(account.ERPAccountNumber, out var erpCustomer))
            {
                unknown.Add(account.ERPAccountNumber);
                continue;
            }
            //account.CreditLimit = B2BPortalDefaults.DefaultCreditLimit + account.CustomerId * 250 + DateTime.UtcNow.Minute * 10;

            account.CreditLimit = erpCustomer.CreditLimit;
            account.ISActive = erpCustomer.IsActive;
            account.LastSyncOnUtc = DateTime.UtcNow;

            await _accountService.UpdateAccountAsync(account);
            updated++;
        }

        if (unknown.Any())
            await _logger.WarningAsync($"B2B Portal: { unknown.Count } accounts not found in the ERP: {string.Join(", ", unknown.Take(20))}");

        await _eventPublisher.PublishAsync(new B2BAccountSyncedEvent(created, updated));

        return (created, updated);
    }

    #region Methods
    #endregion

}
