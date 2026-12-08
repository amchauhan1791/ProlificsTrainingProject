using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Directory;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Stores;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Discounts;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public class B2BPriceCalculationService : PriceCalculationService
{
    #region Fields
    protected readonly B2BPortalSettings _b2BPortalSettings;
    protected readonly IB2BContractPriceService _contractPriceService;
    #endregion

    #region Ctor
    public B2BPriceCalculationService(
        CatalogSettings catalogSettings,
        CurrencySettings currencySettings,
        ICategoryService categoryService,
        ICurrencyService currencyService,
        ICustomerService customerService,
        IDiscountService discountService,
        IManufacturerService manufacturerService,
        IProductAttributeParser productAttributeParser,
        IProductService productService,
        IStaticCacheManager staticCacheManager,
        IB2BContractPriceService contractPriceService,
        B2BPortalSettings b2BPortalSettings) : base(
            catalogSettings,
            currencySettings,
            categoryService,
            currencyService,
            customerService,
            discountService,
            manufacturerService,
            productAttributeParser,
            productService,
            staticCacheManager)
    {
        _contractPriceService = contractPriceService;
        _b2BPortalSettings = b2BPortalSettings;
    }
    #endregion

    #region Methods
    /// <summary>
    /// Gets the final price
    /// </summary>
    /// <param name="product">Product</param>
    /// <param name="customer">The customer</param>
    /// <param name="store">Store</param>
    /// <param name="overriddenProductPrice">Overridden product price. If specified, then it'll be used instead of a product price. For example, used with product attribute combinations</param>
    /// <param name="additionalCharge">Additional charge</param>
    /// <param name="includeDiscounts">A value indicating whether include discounts or not for final price computation</param>
    /// <param name="quantity">Shopping cart item quantity</param>
    /// <param name="rentalStartDate">Rental period start date (for rental products)</param>
    /// <param name="rentalEndDate">Rental period end date (for rental products)</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the final price without discounts, Final price, Applied discount amount, Applied discounts
    /// </returns>
    public override async Task<(decimal priceWithoutDiscounts, decimal finalPrice, decimal appliedDiscountAmount, List<Discount> appliedDiscounts)> GetFinalPriceAsync(Product product,
        Customer customer,
        Store store,
        decimal? overriddenProductPrice,
        decimal additionalCharge,
        bool includeDiscounts,
        int quantity,
        DateTime? rentalStartDate,
        DateTime? rentalEndDate)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (!_b2BPortalSettings.Enabled)
            return await base.GetFinalPriceAsync(product, customer, store, overriddenProductPrice, additionalCharge, includeDiscounts, quantity, rentalStartDate, rentalEndDate);

        var contractPrice = await _contractPriceService.GetContractPriceAsync(customerId: customer?.Id ?? 0, product.Id, store?.Id ?? 0);

        if (!contractPrice.HasValue)
        { 
            return await base.GetFinalPriceAsync(product, customer, store, overriddenProductPrice, additionalCharge, includeDiscounts, quantity, rentalStartDate, rentalEndDate);
        }

        var price = Math.Max(contractPrice.Value + additionalCharge, decimal.Zero);

        return (price, price, decimal.Zero, new List<Discount>());
    }

    #endregion
}
