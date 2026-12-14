using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.B2BPortal.Factories;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Plugin.Misc.B2BPortal.Services.Diagnostics;
using Nop.Plugin.Misc.B2BPortal.Services.ERP;
using Nop.Plugin.Misc.B2BPortal.Services.Search;
using Nop.Services.Catalog;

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
        services.AddScoped<IB2BContractPriceService, B2BContractPriceService>();
        services.AddScoped<IPriceCalculationService, B2BPriceCalculationService>();
        services.AddScoped<IB2BErpOrderExportService, B2BErpOrderExportService>();
        services.AddScoped<IB2BSearchIndexService, B2BSearchIndexService>();
        services.AddScoped<IB2BSearchService, B2BSearchService>();

        //Day 10: health checks for the Diagnostics page
        services.AddScoped<IB2BDiagnosticsService, B2BDiagnosticsService>();

        //factories registration
        services.AddScoped<IB2BCustomerAccountModelFactory, B2BCustomerAccountModelFactory>();
        services.AddScoped<IB2BNoticeModelFactory, B2BNoticeModelFactory>();
        services.AddScoped<IB2BContractPriceModelFactory, B2BContractPriceModelFactory>();

        //httpClient service registration
        services.AddHttpClient<IErpClient, ErpClient>();
        services.AddHttpClient<IAlgoliaClient, AlgoliaClient>();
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
