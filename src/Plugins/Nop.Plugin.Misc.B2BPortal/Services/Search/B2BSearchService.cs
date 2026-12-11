using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Services.Customers;

namespace Nop.Plugin.Misc.B2BPortal.Services.Search;
public class B2BSearchService : IB2BSearchService
{
    #region Fields

    protected readonly B2BSearchSettings _searchSettings;
    protected readonly IAlgoliaClient _algoliaClient;
    protected readonly ICustomerService _customerService;
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;

    #endregion

    #region Ctor

    public B2BSearchService(B2BSearchSettings searchSettings,
        IAlgoliaClient algoliaClient,
        ICustomerService customerService,
        IStaticCacheManager staticCacheManager,
        IStoreContext storeContext,
        IWorkContext workContext)
    {
        _searchSettings = searchSettings;
        _algoliaClient = algoliaClient;
        _customerService = customerService;
        _staticCacheManager = staticCacheManager;
        _storeContext = storeContext;
        _workContext = workContext;
    }

    #endregion

    #region Methods
    public string BuildFilters(int storeId, IList<int> customerRoleIds) 
    {
        var stores = new[] { 0, storeId }.Distinct().Select(id => $"storeIds={id}");
        var roles = new[] { 0 }.Concat(customerRoleIds ?? new List<int>()).Distinct().OrderBy(id => id).Select(id => $"roleIds={id}");

        return $"({string.Join(" OR ", stores)}) AND ({string.Join(" OR ", roles)})";
    }

    public virtual async Task<List<int>> SearchForCurrentCustomerAsync(string keywords, bool isLocalized)
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var customer = await _workContext.GetCurrentCustomerAsync();
        var roleIds = await _customerService.GetCustomerRoleIdsAsync(customer);

        return await SearchAsync(keywords, isLocalized, store.Id, roleIds);
    }

    public virtual async Task<List<int>> SearchAsync(string keywords, bool isLocalized, int storeId, IList<int> customerRoleIds)
    {
        //throwing is fine here: nopCommerce catches it and runs the standard SQL search
        //(CatalogSettings.UseStandardSearchWhenSearchProviderThrowsException)
        if (!_algoliaClient.IsConfigured)
            throw new AlgoliaException("Algolia is not configured (B2B Portal > Search (Algolia))");

        var filters = BuildFilters(storeId, customerRoleIds);
        var maxHits = _searchSettings.MaxHits is > 0 and <= 1000 ? _searchSettings.MaxHits : 500;
        //one store has one language unless it has 2+ published languages; then localized names are searched too
        var restrictTo = isLocalized ? null : new List<string> { "name", "sku", "categories", "manufacturers", "shortDescription", "localizedName" };

        //the catalog page asks again for every page / sort change: cache the ids for a minute (fewer Algolia operations = lower bill).
        //roles are part of the key, so two customers with the same roles share the entry
        var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(B2BPortalDefaults.Search.ResultsCacheKey,
            keywords.Trim().ToLowerInvariant(), filters, isLocalized);

        return await _staticCacheManager.GetAsync(cacheKey, async () =>
        {
            var response = await _algoliaClient.SearchAsync(_searchSettings.IndexName, keywords, filters, maxHits, restrictTo);

            return response.Hits
                .Select(hit => int.TryParse(hit.ObjectId, out var id) ? id : 0)
                .Where(id => id > 0)
                .ToList();
        });
    }

    #endregion
}
