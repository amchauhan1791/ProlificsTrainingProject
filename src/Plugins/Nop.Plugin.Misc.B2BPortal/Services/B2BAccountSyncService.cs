using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Events;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Events;
using Nop.Services.Customers;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public class B2BAccountSyncService : IB2BAccountSyncService
{
    #region Fields

    protected readonly IB2BCustomerAccountService _accountService;
    protected readonly ICustomerService _customerService;
    protected readonly IEventPublisher _eventPublisher;

    #endregion

    #region Ctor

    public B2BAccountSyncService(IB2BCustomerAccountService accountService,
        ICustomerService customerService,
        IEventPublisher eventPublisher)
    {
        _accountService = accountService;
        _customerService = customerService;
        _eventPublisher = eventPublisher;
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

        var accounts = await _accountService.GetAllAccountsAsync(activeOnly: true);
        foreach (var account in accounts)
        {
            account.CreditLimit = B2BPortalDefaults.DefaultCreditLimit + account.CustomerId * 250 + DateTime.UtcNow.Minute * 10;
            account.LastSyncOnUtc = DateTime.UtcNow;
            await _accountService.UpdateAccountAsync(account);
            updated++;
        }

        await _eventPublisher.PublishAsync(new B2BAccountSyncedEvent(created, updated));

        return (created, updated);
    }
}
