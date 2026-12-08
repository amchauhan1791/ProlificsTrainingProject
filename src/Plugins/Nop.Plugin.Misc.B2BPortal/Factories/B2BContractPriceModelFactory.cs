using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.B2BContractPrice;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Stores;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Framework.Extensions;
using Nop.Web.Framework.Models.Extensions;

namespace Nop.Plugin.Misc.B2BPortal.Factories;
public class B2BContractPriceModelFactory : IB2BContractPriceModelFactory
{
    #region Fields

    protected readonly IB2BContractPriceService _contractPriceService;
    protected readonly IBaseAdminModelFactory _baseAdminModelFactory;
    protected readonly ICustomerService _customerService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IProductService _productService;
    protected readonly IStoreService _storeService;

    #endregion

    #region Ctor

    public B2BContractPriceModelFactory(IB2BContractPriceService contractPriceService,
        IBaseAdminModelFactory baseAdminModelFactory,
        ICustomerService customerService,
        ILocalizationService localizationService,
        IProductService productService,
        IStoreService storeService)
    {
        _contractPriceService = contractPriceService;
        _baseAdminModelFactory = baseAdminModelFactory;
        _customerService = customerService;
        _localizationService = localizationService;
        _productService = productService;
        _storeService = storeService;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Text of the "all stores" option (StoreId = 0)
    /// </summary>
    protected virtual async Task<string> GetAllStoresTextAsync()
    {
        return await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.ContractPrices.AllStores");
    }

    #endregion

    #region Methods

    /// <summary>
    /// Prepare contract price search model (search panel + grid settings)
    /// </summary>
    /// <param name="searchModel">Contract price search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price search model
    /// </returns>
    public virtual async Task<B2BContractPriceSearchModel> PrepareB2BContractPriceSearchModelAsync(B2BContractPriceSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //prepare available stores (the shared admin factory adds the "All" item with value 0)
        await _baseAdminModelFactory.PrepareStoresAsync(searchModel.AvailableStores);

        //no point in a store filter when there is only one store
        searchModel.HideStoresList = searchModel.AvailableStores.SelectionIsNotPossible();

        //prepare page parameters (page size from AdminAreaSettings)
        searchModel.SetGridPageSize();

        return searchModel;
    }

    /// <summary>
    /// Prepare paged contract price list model (one page of grid rows)
    /// </summary>
    /// <param name="searchModel">Contract price search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price list model
    /// </returns>
    public virtual async Task<B2BContractPriceListModel> PrepareB2BContractPriceListModelAsync(B2BContractPriceSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //get contract prices (grid pages are 1-based, IPagedList is 0-based)
        var contractPrices = await _contractPriceService.SearchContractPricesAsync(customerEmail: searchModel.SearchCustomerEmail,
            productKeywords: searchModel.SearchProduct,
            storeId: searchModel.SearchStoreId,
            pageIndex: searchModel.Page - 1,
            pageSize: searchModel.PageSize);

        //load the customers, products and stores of this page ONCE (3 queries instead of 2 per row)
        var customers = (await _customerService.GetCustomersByIdsAsync(contractPrices.Select(price => price.CustomerId).Distinct().ToArray()))
            .ToDictionary(customer => customer.Id);
        var products = (await _productService.GetProductsByIdsAsync(contractPrices.Select(price => price.ProductId).Distinct().ToArray()))
            .ToDictionary(product => product.Id);
        var stores = (await _storeService.GetAllStoresAsync()).ToDictionary(store => store.Id);
        var allStoresText = await GetAllStoresTextAsync();

        //prepare grid model
        var model = await new B2BContractPriceListModel().PrepareToGridAsync(searchModel, contractPrices, () =>
        {
            return contractPrices.Select(contractPrice =>
            {
                customers.TryGetValue(contractPrice.CustomerId, out var customer);
                products.TryGetValue(contractPrice.ProductId, out var product);

                return new B2BContractPriceModel
                {
                    Id = contractPrice.Id,
                    CustomerId = contractPrice.CustomerId,
                    CustomerEmail = customer?.Email,
                    ProductId = contractPrice.ProductId,
                    ProductSku = product?.Sku,
                    ProductName = product?.Name,
                    ProductPrice = product?.Price ?? decimal.Zero,
                    StoreId = contractPrice.StoreId,
                    StoreName = contractPrice.StoreId == 0
                        ? allStoresText
                        : stores.TryGetValue(contractPrice.StoreId, out var store) ? store.Name : string.Empty,
                    Price = contractPrice.Price
                };
            }).ToAsyncEnumerable();
        });

        return model;
    }

    /// <summary>
    /// Prepare contract price model
    /// </summary>
    /// <param name="model">Contract price model; pass null to build it from the entity</param>
    /// <param name="contractPrice">Contract price; null for a new one</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model (keeps posted values)</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price model
    /// </returns>
    public virtual async Task<B2BContractPriceModel> PrepareB2BContractPriceModelAsync(B2BContractPriceModel model,
        B2BContractPrice contractPrice, bool excludeProperties = false)
    {
        if (contractPrice is not null)
        {
            //fill in model values from the entity
            if (model is null)
            {
                model = new B2BContractPriceModel
                {
                    Id = contractPrice.Id,
                    StoreId = contractPrice.StoreId,
                    Price = contractPrice.Price
                };
            }

            //customer and product cannot be changed on the edit page: always read them from the entity (they are not posted back)
            var customer = await _customerService.GetCustomerByIdAsync(contractPrice.CustomerId);
            var product = await _productService.GetProductByIdAsync(contractPrice.ProductId);

            model.CustomerId = contractPrice.CustomerId;
            model.CustomerEmail = customer?.Email;
            model.ProductId = contractPrice.ProductId;
            model.ProductSku = product?.Sku;
            model.ProductName = product?.Name;
            model.ProductPrice = product?.Price ?? decimal.Zero;
        }

        //set default values for the new model
        model ??= new B2BContractPriceModel();

        //prepare available stores: "All stores" (0) plus every store; a store-specific row wins over the "All stores" row
        await _baseAdminModelFactory.PrepareStoresAsync(model.AvailableStores, true, await GetAllStoresTextAsync());

        return model;
    }

    #endregion
}
