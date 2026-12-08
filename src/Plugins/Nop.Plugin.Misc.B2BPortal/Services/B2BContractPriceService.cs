using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public class B2BContractPriceService : IB2BContractPriceService
{
    #region Fields
    protected readonly IRepository<B2BContractPrice> _contractPriceRepository;
    protected readonly IRepository<Customer> _customerRepository;
    protected readonly IRepository<Product> _productRepository;
    protected readonly IShortTermCacheManager _shortTermCacheManager;

    #endregion

    #region Ctor
    public B2BContractPriceService(IRepository<B2BContractPrice> contractPriceRepository,
        IRepository<Customer> customerRepository,
        IRepository<Product> productRepository,
        IShortTermCacheManager shortTermCacheManager)
    {
        _contractPriceRepository = contractPriceRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _shortTermCacheManager = shortTermCacheManager;

    }
    #endregion

    #region Methods
    /// <summary>
    /// Gets the contract price of a customer for a product in a store (cached per request)
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="productId">Product identifier</param>
    /// <param name="storeId">Store identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price; null when there is none
    /// </returns>
    public virtual async Task<decimal?> GetContractPriceAsync(int customerId, int productId, int storeId)
    {
        if (customerId == 0 || productId == 0)
            return null;

        //productId -> price, for this customer and store; built once per request
        var prices = await _shortTermCacheManager.GetAsync(async () =>
        {
            var rows = await _contractPriceRepository.Table
                .Where(price => price.CustomerId == customerId && (price.StoreId == 0 || price.StoreId == storeId))
                .ToListAsync();

            //a store-specific row wins over the all-stores row
            return rows
                .GroupBy(price => price.ProductId)
                .ToDictionary(group => group.Key, group => group.OrderByDescending(price => price.StoreId).First().Price);
        }, B2BPortalDefaults.ContractPricesByCustomerCacheKey, customerId, storeId);

        return prices.TryGetValue(productId, out var contractPrice) ? contractPrice : null;
    }

    /// <summary>
    /// Searches contract prices one page at a time (used by the admin grid; no cache)
    /// </summary>
    /// <param name="customerEmail">Customer email (contains); null to load all records</param>
    /// <param name="productKeywords">Product name or SKU (contains); null to load all records</param>
    /// <param name="storeId">Store identifier; 0 to load all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract prices
    /// </returns>
    public virtual async Task<IPagedList<B2BContractPrice>> SearchContractPricesAsync(string customerEmail = null,
        string productKeywords = null,
        int storeId = 0,
        int pageIndex = 0,
        int pageSize = int.MaxValue)
    {
        //filters on customer and product columns are JOINs in SQL; still COUNT + one page, no rows loaded in memory
        return await _contractPriceRepository.GetAllPagedAsync(query =>
        {
            if (!string.IsNullOrWhiteSpace(customerEmail))
            {
                var email = customerEmail.Trim();
                query = from price in query
                        join customer in _customerRepository.Table on price.CustomerId equals customer.Id
                        where customer.Email.Contains(email)
                        select price;
            }

            if (!string.IsNullOrWhiteSpace(productKeywords))
            {
                var text = productKeywords.Trim();
                query = from price in query
                        join product in _productRepository.Table on price.ProductId equals product.Id
                        where product.Name.Contains(text) || product.Sku.Contains(text)
                        select price;
            }

            //same store filter as the notice list: "all stores" rows + rows of the store
            if (storeId > 0)
                query = query.Where(price => price.StoreId == 0 || price.StoreId == storeId);

            return query
                .OrderBy(price => price.CustomerId)
                .ThenBy(price => price.ProductId)
                .ThenBy(price => price.StoreId);
        }, pageIndex, pageSize);
    }

    /// <summary>
    /// Gets a contract price
    /// </summary>
    /// <param name="contractPriceId">Contract price identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price; null when it does not exist
    /// </returns>
    public virtual async Task<B2BContractPrice> GetContractPriceByIdAsync(int contractPriceId)
    {
        //"cache => default" = default entity cache key (Nop.b2bcontractprice.byid.{id}), cleared by B2BContractPriceCacheEventConsumer
        return await _contractPriceRepository.GetByIdAsync(contractPriceId, cache => default);
    }

    /// <summary>
    /// Gets the contract price row of a customer, product and store (exact store, used to prevent duplicates)
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="productId">Product identifier</param>
    /// <param name="storeId">Store identifier; 0 = the "all stores" row</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the contract price; null when it does not exist
    /// </returns>
    public virtual async Task<B2BContractPrice> GetContractPriceByCustomerAndProductAsync(int customerId, int productId, int storeId)
    {
        return await _contractPriceRepository.Table
            .FirstOrDefaultAsync(price => price.CustomerId == customerId && price.ProductId == productId && price.StoreId == storeId);
    }

    /// <summary>
    /// Inserts a contract price
    /// </summary>
    /// <param name="contractPrice">Contract price</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertContractPriceAsync(B2BContractPrice contractPrice)
    {
        ArgumentNullException.ThrowIfNull(contractPrice);

        await _contractPriceRepository.InsertAsync(contractPrice);
    }

    /// <summary>
    /// Updates a contract price
    /// </summary>
    /// <param name="contractPrice">Contract price</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateContractPriceAsync(B2BContractPrice contractPrice)
    {
        ArgumentNullException.ThrowIfNull(contractPrice);

        await _contractPriceRepository.UpdateAsync(contractPrice);
    }

    /// <summary>
    /// Deletes a contract price
    /// </summary>
    /// <param name="contractPrice">Contract price</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteContractPriceAsync(B2BContractPrice contractPrice)
    {
        ArgumentNullException.ThrowIfNull(contractPrice);

        await _contractPriceRepository.DeleteAsync(contractPrice);
    }

    #endregion
}
