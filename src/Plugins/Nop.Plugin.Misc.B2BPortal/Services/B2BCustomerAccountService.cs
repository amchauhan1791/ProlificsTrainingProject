using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Services.Customers;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public class B2BCustomerAccountService : IB2BCustomerAccountService
{
    #region Fields
    protected readonly ICustomerService _customerService;
    protected readonly IRepository<Customer> _customerRepository;
    protected readonly IRepository<B2BCustomerAccount> _accountRepository;
    #endregion

    #region Ctor
    public B2BCustomerAccountService(ICustomerService customerService,
        IRepository<Customer> customerRepository,
        IRepository<B2BCustomerAccount> accountRepository)
    {
        _customerService = customerService;
        _customerRepository = customerRepository;
        _accountRepository = accountRepository;
    }
    #endregion

    #region Methods
    public async Task<B2BCustomerAccount> GetByAccountIdAsync(int accountId)
    {
        return await _accountRepository.GetByIdAsync(accountId, cache => default);
    }

    public async Task<B2BCustomerAccount> GetAccountByCustomerIdAsync(int customerId, int storeId)
    {
        //Table is an IQueryable translated to SQL by LinqToDB
        return await _accountRepository.Table
            .Where(account => account.CustomerId == customerId && (account.StoreId == storeId || account.StoreId == 0))
            .OrderByDescending(account => account.StoreId)
            .FirstOrDefaultAsync();
    }

    public async Task<IPagedList<B2BCustomerAccount>> GetAllAccountsAsync(string erpAccountNumber = null, string customerName = null, 
        int storeId = 0, bool activeOnly = false, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var accoutns =  await _accountRepository.GetAllAsync(async query =>
        {
            if (!string.IsNullOrEmpty(erpAccountNumber))
                query = query.Where(account => account.ERPAccountNumber.Contains(erpAccountNumber));

            if (!string.IsNullOrEmpty(customerName))
            { 
                var customerIds = (from c in _customerRepository.Table
                               where c.FirstName.Contains(customerName) || c.LastName.Contains(customerName)
                               select c.Id).ToListAsync();

                query = query.Where(account => customerIds.Result.Contains(account.CustomerId));
            }

            if (storeId > 0)
                query = query.Where(account => account.StoreId == storeId);

            if (activeOnly)
                query = query.Where(account => account.ISActive);

            return query.OrderBy(account => account.ERPAccountNumber);
        });

        //paging
        return new PagedList<B2BCustomerAccount>(accoutns, pageIndex, pageSize);
    }

    public async Task InsertAccountAsync(B2BCustomerAccount account)
    {
        account.CreatedOnUtc = account.UpdatedOnUtc = DateTime.UtcNow;
        await _accountRepository.InsertAsync(account);
    }

    public async Task UpdateAccountAsync(B2BCustomerAccount account)
    {
        account.UpdatedOnUtc = DateTime.UtcNow;
        await _accountRepository.UpdateAsync(account);
    }

    public async Task DeleteAccountAsync(B2BCustomerAccount account)
    {
        await _accountRepository.DeleteAsync(account);
    }
    #endregion

}
