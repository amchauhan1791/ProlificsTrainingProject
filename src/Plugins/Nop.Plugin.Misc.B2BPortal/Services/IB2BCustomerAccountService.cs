using Nop.Core;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public interface IB2BCustomerAccountService
{
    Task<B2BCustomerAccount> GetByAccountIdAsync(int accountId);
    Task<B2BCustomerAccount> GetAccountByCustomerIdAsync(int customerId, int storeId);
    Task<IPagedList<B2BCustomerAccount>> GetAllAccountsAsync(string erpAccountNumber = null, string customerName = null,
        int storeId = 0, bool activeOnly = false, int pageIndex = 0, int pageSize = int.MaxValue);
    Task InsertAccountAsync(B2BCustomerAccount account);
    Task UpdateAccountAsync(B2BCustomerAccount account);
    Task DeleteAccountAsync(B2BCustomerAccount account);
}
