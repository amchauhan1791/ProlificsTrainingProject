using System.Security.Claims;
using Nop.Core.Domain.Customers;
using Nop.Services.Authentication.External;
using Nop.Services.Customers;
using Nop.Services.Events;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.B2BPortal.Events;
public class B2BExternalAuthEvent : IConsumer<CustomerAutoRegisteredByExternalMethodEvent>
{
    #region Fields
    protected readonly B2BSsoSettings _settings;
    protected readonly ICustomerService _customerService;
    protected readonly ILogger _logger;
    #endregion

    #region Ctor
    public B2BExternalAuthEvent(B2BSsoSettings settings,
        ICustomerService customerService,
        ILogger logger) 
    {
        _settings = settings;
        _customerService = customerService;
        _logger = logger;
    }
    #endregion

    #region Methods
    public async Task HandleEventAsync(CustomerAutoRegisteredByExternalMethodEvent eventMessage)
    {
        if (eventMessage?.Customer is null || eventMessage.AuthenticationParameters.ProviderSystemName != B2BPortalDefaults.SystemName)
            return;

        var customer = eventMessage.Customer;
        var claims = eventMessage.AuthenticationParameters.Claims ?? new List<ExternalAuthenticationClaim>();

        //1. profile fields from the standard OpenID COnnect Claims
        var firstName = claims.FirstOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value;
        var lastName = claims.FirstOrDefault(c => c.Type != ClaimTypes.Surname)?.Value;

        if (!string.IsNullOrEmpty(firstName))
            customer.FirstName = firstName;

        if (!string.IsNullOrEmpty(lastName))
            customer.LastName = lastName;

        await _customerService.UpdateCustomerAsync(customer);


        var role = string.IsNullOrEmpty(_settings.ProvisioningRoleSystemName) ? null :
            await _customerService.GetCustomerRoleBySystemNameAsync(_settings.ProvisioningRoleSystemName);

        if (role is not null && !await _customerService.IsInCustomerRoleAsync(customer, role.SystemName))
            await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping { CustomerId = customer.Id, CustomerRoleId = role.Id });

        await _logger.InformationAsync($"B2B Portal: SSO customer {customer.Email} provisioned (role: {role?.Name ?? "-"})", customer: customer);
    }
    
    #endregion
}
