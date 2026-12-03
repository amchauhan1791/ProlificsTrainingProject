using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.B2BCustomerAccounts;

namespace Nop.Plugin.Misc.B2BPortal.Factories;
public interface IB2BCustomerAccountModelFactory
{
    Task<B2BCustomerAccountSearchModel> PrepareB2BCustomerAccountSearchModelAsync(B2BCustomerAccountSearchModel searchModel);

    Task<B2BCustomerAccountListModel> PrepareB2BCustomerAccountListModelAsync(B2BCustomerAccountSearchModel searchModel);

    Task<B2BCustomerAccountModel> PrepareB2BCustomerAccountModelAsync(B2BCustomerAccountModel model, B2BCustomerAccount account);
}
