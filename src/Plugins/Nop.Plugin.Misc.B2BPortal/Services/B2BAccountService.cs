using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Plugin.Misc.B2BPortal.Models;
using Nop.Services.Customers;
using Nop.Services.Localization;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public class B2BAccountService : IB2BAccountService
{
    #region Fields

    protected readonly B2BPortalSettings _b2bPortalSettings;
    protected readonly ICustomerService _customerService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IStoreContext _storeContext;

    #endregion

    #region Ctor

    /// <summary>
    /// B2BPortalSettings is injected directly: nopCommerce has already loaded it for the CURRENT store
    /// </summary>
    public B2BAccountService(B2BPortalSettings b2bPortalSettings,
        ICustomerService customerService,
        ILocalizationService localizationService,
        IStoreContext storeContext)
    {
        _b2bPortalSettings = b2bPortalSettings;
        _customerService = customerService;
        _localizationService = localizationService;
        _storeContext = storeContext;
    }

    #endregion

    #region Methods
    public async Task<bool> CanAccessPortalAsync(Customer customer)
    {
        if (!_b2bPortalSettings.Enabled)
            return false;

        if (!await _customerService.IsRegisteredAsync(customer))
            return false;

        if (string.IsNullOrWhiteSpace(_b2bPortalSettings.AllowCustomerRoleSystemName))
            return true;

        return await _customerService.IsInCustomerRoleAsync(customer, _b2bPortalSettings.AllowCustomerRoleSystemName);
    }

    public async Task<PortalModel> GetAccountSummaryAsync(Customer customer)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var roles = await _customerService.GetCustomerRolesAsync(customer);

        var displayName = await _customerService.GetCustomerFullNameAsync(customer);
        if (string.IsNullOrWhiteSpace(displayName))
            displayName = customer.Email;

        var welcomeFormat = await _localizationService.GetResourceAsync($"{B2BPortalDefaults.LocalePrifix}.Portal.Welcome");

        return new PortalModel
        {
            PortalTitle = _b2bPortalSettings.PortalTitle,
            WelcomeText = string.Format(welcomeFormat, displayName),
            StoreName = store.Name,
            CustomerRoles = roles.Select(role => role.Name).ToList(),
            MinimumOrderAmount = _b2bPortalSettings.MinimumOrderAmount,

            //mock ERP values (Day 3 moves them to our own table, Day 8 reads them from the real ERP)
            AccountNumber = $"HS-{customer.Id:D6}",
            CreditLimit = 5000
        };
    }
    #endregion
}
