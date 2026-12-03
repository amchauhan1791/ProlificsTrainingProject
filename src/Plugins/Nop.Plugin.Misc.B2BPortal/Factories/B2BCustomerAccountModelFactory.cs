using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.B2BCustomerAccounts;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Stores;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Areas.Admin.Infrastructure.Mapper.Extensions;
using Nop.Web.Areas.Admin.Models.Catalog;
using Nop.Web.Framework.Extensions;
using Nop.Web.Framework.Models.Extensions;

namespace Nop.Plugin.Misc.B2BPortal.Factories;
public class B2BCustomerAccountModelFactory : IB2BCustomerAccountModelFactory
{
    #region Fields
    protected readonly CatalogSettings _catalogSettings;
    protected readonly ICustomerService _customerService;
    protected readonly IB2BCustomerAccountService _accountService;
    protected readonly IBaseAdminModelFactory _baseAdminModelFactory;
    protected readonly ILocalizationService _localizationService;
    protected readonly IStoreService _storeService;
    #endregion

    #region Ctor
    public B2BCustomerAccountModelFactory(CatalogSettings catalogSettings,
        ICustomerService customerService,
        IB2BCustomerAccountService accountService,
        IBaseAdminModelFactory baseAdminModelFactory,
        ILocalizationService localizationService,
        IStoreService storeService)
    {
        _catalogSettings = catalogSettings;
        _customerService = customerService;
        _accountService = accountService;
        _baseAdminModelFactory = baseAdminModelFactory;
        _storeService = storeService;
        _localizationService = localizationService;
        
    }
    #endregion

    #region Methods
    public async Task<B2BCustomerAccountSearchModel> PrepareB2BCustomerAccountSearchModelAsync(B2BCustomerAccountSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //prepare available stores
        await _baseAdminModelFactory.PrepareStoresAsync(searchModel.AvailableStores);

        searchModel.HideStoresList = _catalogSettings.IgnoreStoreLimitations || searchModel.AvailableStores.SelectionIsNotPossible();

        //prepare "published" filter (0 - all; 1 - published only; 2 - unpublished only)
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "0",
            Text = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.B2BCustomerAccount.Search.Fields.All")
        });
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "1",
            Text = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.B2BCustomerAccount.Search.Fields.Active")
        });
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "2",
            Text = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.B2BCustomerAccount.Search.Fields.InActive")
        });

        //prepare page parameters
        searchModel.SetGridPageSize();

        return searchModel;
    }

    public async Task<B2BCustomerAccountListModel> PrepareB2BCustomerAccountListModelAsync(B2BCustomerAccountSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        var accounts = await _accountService.GetAllAccountsAsync(erpAccountNumber: searchModel.ERPAccountNumber, customerName: searchModel.CustomerName, 
            storeId: searchModel.SelectedStoreId, activeOnly: searchModel.SelectedActiveId == 1);

        //prepare grid model
        var model = await new B2BCustomerAccountListModel().PrepareToGridAsync(searchModel, accounts, () =>
        {
            return accounts.SelectAwait(async account =>
            {
                var cname = await _customerService.GetCustomerByIdAsync(account.CustomerId);
                var sname = await _storeService.GetStoreByIdAsync(account.StoreId);
                //fill in model values from the entity
                var categoryModel = new B2BCustomerAccountModel()
                {
                    Id = account.Id,
                    ErpAccountNumber = account.ERPAccountNumber,
                    CustomerName = cname != null ? await _customerService.GetCustomerFullNameAsync(cname) : string.Empty,
                    StoreName = sname.Name,
                    CreditLimit = account.CreditLimit,
                    IsActive = account.ISActive
                };

                return categoryModel;
            });
        });

        return model;
    }

    public async Task<B2BCustomerAccountModel> PrepareB2BCustomerAccountModelAsync(B2BCustomerAccountModel model, B2BCustomerAccount account)
    {
        if (account == null)
        {
            if (model == null)
                model = new B2BCustomerAccountModel();

            var customer = await _customerService.GetCustomerByIdAsync(account.CustomerId);
            var store = await _storeService.GetStoreByIdAsync(account.StoreId);

            model.Id = account.Id;
            model.ErpAccountNumber = account.ERPAccountNumber;
            model.CreditLimit = account.CreditLimit;
            model.IsActive = account.ISActive;
            model.CustomerId = account.CustomerId;
            model.CustomerName = customer != null ? await _customerService.GetCustomerFullNameAsync(customer) : string.Empty;
            model.StoreId = account.StoreId;
            model.StoreName = store != null ? store.Name : string.Empty;
        }

        return model;
    }
    #endregion
}
