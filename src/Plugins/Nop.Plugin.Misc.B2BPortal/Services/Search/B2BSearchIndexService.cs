using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Security;
using Nop.Core.Domain.Stores;
using Nop.Data;
using Nop.Services.Configuration;
using Nop.Services.Logging;


namespace Nop.Plugin.Misc.B2BPortal.Services.Search;
public class B2BSearchIndexService : IB2BSearchIndexService
{
    #region Fields
    protected const int CHUNK_SIZE = 1000;
    protected readonly B2BSearchSettings _searchSettings;
    protected readonly IAlgoliaClient _algoliaClient;
    protected readonly ILogger _logger;
    protected readonly IRepository<AclRecord> _aclRepository;
    protected readonly IRepository<Category> _categoryRepository;
    protected readonly IRepository<LocalizedProperty> _localizedPropertyRepository;
    protected readonly IRepository<Manufacturer> _manufacturerRepository;
    protected readonly IRepository<Product> _productRepository;
    protected readonly IRepository<ProductCategory> _productCategoryRepository;
    protected readonly IRepository<ProductManufacturer> _productManufacturerRepository;
    protected readonly IRepository<StoreMapping> _storeMappingRepository;
    protected readonly ISettingService _settingService;
    protected readonly IStaticCacheManager _staticCacheManager;
    #endregion

    #region Ctor
    public B2BSearchIndexService(B2BSearchSettings searchSettings,
         IAlgoliaClient algoliaClient,
         ILogger logger,
         IRepository<AclRecord> aclRepository,
         IRepository<Category> categoryRepository,
         IRepository<LocalizedProperty> localizedPropertyRepository,
         IRepository<Manufacturer> manufacturerRepository,
         IRepository<Product> productRepository,
         IRepository<ProductCategory> productCategoryRepository,
         IRepository<ProductManufacturer> productManufacturerRepository,
         IRepository<StoreMapping> storeMappingRepository,
         ISettingService settingService,
         IStaticCacheManager staticCacheManager)
    {
        _searchSettings = searchSettings;
        _algoliaClient = algoliaClient;
        _logger = logger;
        _aclRepository = aclRepository;
        _categoryRepository = categoryRepository;
        _localizedPropertyRepository = localizedPropertyRepository;
        _manufacturerRepository = manufacturerRepository;
        _productRepository = productRepository;
        _productCategoryRepository = productCategoryRepository;
        _productManufacturerRepository = productManufacturerRepository;
        _storeMappingRepository = storeMappingRepository;
        _settingService = settingService;
        _staticCacheManager = staticCacheManager;
    }

    #endregion

    #region Utilities
    protected static bool IsSearchable(Product product) 
    {
        return product.Published && !product.Deleted && product.VisibleIndividually;
    }
    protected async Task<IList<AlgoliaProductRecord>> BuildRecordsAsync(IList<Product> products) 
    {
        var ids = products.Select(p => p.Id).ToList();

        var categoryNames = await _categoryRepository.Table
            .Where(c => !c.Deleted && c.Published)
            .ToDictionaryAsync(c => c.Id, c => c.Name);
        var manufacturerNames = await _manufacturerRepository.Table
            .Where(c => !c.Deleted && c.Published)
            .ToDictionaryAsync(c => c.Id, c => c.Name);

        var productCategories = (await _productCategoryRepository.Table.Where(pc => ids.Contains(pc.ProductId)).ToListAsync())
            .ToLookup(pc => pc.ProductId);
        var productManufacturers = (await _productManufacturerRepository.Table.Where(pm => ids.Contains(pm.ProductId)).ToListAsync())
            .ToLookup(pc => pc.ProductId);
        var storeMappings = (await _storeMappingRepository.Table.Where(sm => sm.EntityName == nameof(Product) && ids.Contains(sm.EntityId)).ToListAsync())
            .ToLookup(sm => sm.EntityId);
        var aclRecords = (await _aclRepository.Table.Where(acl => acl.EntityName == nameof(Product) && ids.Contains(acl.EntityId)).ToListAsync())
            .ToLookup(acl => acl.EntityId);
        var localizedNames = (await _localizedPropertyRepository.Table
            .Where(lp => lp.LocaleKeyGroup == nameof(Product) && lp.LocaleKey == nameof(Product.Name) && ids.Contains(lp.EntityId)).ToListAsync())
            .ToLookup(lp => lp.EntityId);

        return products.Select(p => new AlgoliaProductRecord
        {
            ObjectId = p.Id.ToString(),
            Name = p.Name,
            LocalizedName = localizedNames[p.Id].Select(lp => lp.LocaleValue).Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().ToList(),
            Sku = p.Sku,
            ManufacturerPartNumber = p.ManufacturerPartNumber,
            ShortDescription = p.ShortDescription,
            Categories = productCategories[p.Id].Select(pc => categoryNames.GetValueOrDefault(pc.CategoryId)).Where(n => n is not null).ToList(),
            Manufacturers = productManufacturers[p.Id].Select(pc => categoryNames.GetValueOrDefault(pc.ManufacturerId)).Where(n => n is not null).ToList(),
            StoreIds = p.LimitedToStores ? storeMappings[p.Id].Select(sm => sm.StoreId).Distinct().ToList() : new List<int> { 0 },
            RoleIds = p.SubjectToAcl ? aclRecords[p.Id].Select(acl => acl.CustomerRoleId).Distinct().ToList() : new List<int> { 0 },
            MarkAsNew = p.MarkAsNew,
            DisplayOrder = p.DisplayOrder,
        }).ToList();
        
    }

    protected async Task SaveLastIndexAsync(DateTime startedOnUtc, bool indexChanged) 
    {
        _searchSettings.LastIndexOnUtc = startedOnUtc;
        await _settingService.SaveSettingAsync(_searchSettings, settings => settings.LastIndexOnUtc);

        if (indexChanged)
            await _staticCacheManager.RemoveByPrefixAsync(B2BPortalDefaults.Search.ResultPrefix);
    }
    #endregion

    #region Methods

    public async Task<int> RebuildIndexAsync()
    {
        var startedOnUtc = DateTime.UtcNow;
        var liveIndex = _searchSettings.IndexName;
        var tempIndex = $"{liveIndex}_tmp";

        await _algoliaClient.SetSettingsAsync(tempIndex);

        var total = 0;
        long lastTaskId = 0;
        var lastId = 0;

        while (true)
        {
            var products = await _productRepository.Table
                .Where(p => p.Id > lastId && p.Published && !p.Deleted && p.VisibleIndividually)
                .OrderBy(p => p.Id)
                .Take(CHUNK_SIZE)
                .ToListAsync();

            if (!products.Any())
                break;

            lastTaskId = await _algoliaClient.SaveObjectsAsync(tempIndex, await BuildRecordsAsync(products));
            total += products.Count;
            lastId = products.Last().Id;
        }

        if (lastTaskId > 0)
            await _algoliaClient.WaitTaskAsync(tempIndex, lastTaskId);
        var moveTaskId = await _algoliaClient.MoveIndexAsync(tempIndex, liveIndex);
        await _algoliaClient.WaitTaskAsync(liveIndex, moveTaskId);

        await SaveLastIndexAsync(startedOnUtc, true);
        await _logger.InformationAsync($"B2B Portal search: index '{liveIndex}' rebuild with {total} products");

        return total;
    }

    public async Task<(int Updated, int Deleted)> UpdateChangedProductsAsync()
    {
        if (!_searchSettings.LastIndexOnUtc.HasValue)
            return (await RebuildIndexAsync(), 0);


        var startedOnUtc = DateTime.UtcNow;

        var since = _searchSettings.LastIndexOnUtc.Value.AddMinutes(-1);

        var changed = await _productRepository.Table
            .Where(p => p.UpdatedOnUtc >= since)
            .OrderBy(p => p.Id)
            .ToListAsync();

        var toSave = changed.Where(IsSearchable).ToList();
        var toDelete = changed.Where(p => !IsSearchable(p)).Select(p => p.Id.ToString()).ToList();

        foreach (var chunk in toSave.Chunk(CHUNK_SIZE))
            await _algoliaClient.SaveObjectsAsync(_searchSettings.IndexName, await BuildRecordsAsync(chunk));
        foreach (var chunk in toDelete.Chunk(CHUNK_SIZE))
            await _algoliaClient.DeleteObjectsAsync(_searchSettings.IndexName, chunk);

        await SaveLastIndexAsync(startedOnUtc, changed.Any());

        return (toSave.Count, toDelete.Count);
    }

    public async Task DeleteProductsAsync(IList<int> productIds)
    {
        if (!productIds.Any())
            return;

        await _algoliaClient.DeleteObjectsAsync(_searchSettings.IndexName, productIds.Select(id => id.ToString()).ToList());
        await _staticCacheManager.RemoveByPrefixAsync(B2BPortalDefaults.Search.ResultPrefix);
    }

    #endregion
}
