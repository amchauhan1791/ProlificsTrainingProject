using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.B2BPortal.Factories;
using Nop.Plugin.Misc.B2BPortal.Services;

namespace Nop.Plugin.Misc.B2BPortal.Infrastructure;
public class NopStartup : INopStartup
{
    /// <summary>
    /// Register the plugin's services
    /// </summary>
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        //scoped = one instance per HTTP request (same as most nopCommerce services)
        services.AddScoped<IB2BAccountService, B2BAccountService>();
        services.AddScoped<IB2BCustomerAccountService, B2BCustomerAccountService>();
        services.AddScoped<IB2BAccountSyncService, B2BAccountSyncService>();
        services.AddScoped<IB2BNoticeService, B2BNoticeService>();

        //factories registration
        services.AddScoped<IB2BCustomerAccountModelFactory, B2BCustomerAccountModelFactory>();
        services.AddScoped<IB2BNoticeModelFactory, B2BNoticeModelFactory>();
    }

    /// <summary>
    /// Add middleware to the request pipeline (not needed yet)
    /// </summary>
    public void Configure(IApplicationBuilder application)
    {
    }

    /// <summary>
    /// Runs after the core startups (Nop.Web uses 2002)
    /// </summary>
    public int Order => 3000;
}
