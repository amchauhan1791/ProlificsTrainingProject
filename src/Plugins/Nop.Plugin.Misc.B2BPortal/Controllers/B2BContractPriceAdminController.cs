using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Factories;
using Nop.Plugin.Misc.B2BPortal.Models.B2BContractPrice;
using Nop.Plugin.Misc.B2BPortal.Security;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class B2BContractPriceAdminController : BasePluginController
{
    #region Fields

    protected readonly IB2BContractPriceModelFactory _contractPriceModelFactory;
    protected readonly IB2BContractPriceService _contractPriceService;
    protected readonly ICustomerService _customerService;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IPermissionService _permissionService;
    protected readonly IProductService _productService;

    #endregion

    #region Ctor

    public B2BContractPriceAdminController(IB2BContractPriceModelFactory contractPriceModelFactory,
        IB2BContractPriceService contractPriceService,
        ICustomerService customerService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPermissionService permissionService,
        IProductService productService)
    {
        _contractPriceModelFactory = contractPriceModelFactory;
        _contractPriceService = contractPriceService;
        _customerService = customerService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
        _productService = productService;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Adds a model error when another row already exists for the same customer, product and store
    /// </summary>
    protected virtual async Task ValidateDuplicateAsync(int customerId, int productId, int storeId, int contractPriceId)
    {
        var existing = await _contractPriceService.GetContractPriceByCustomerAndProductAsync(customerId, productId, storeId);
        if (existing is not null && existing.Id != contractPriceId)
            ModelState.AddModelError(string.Empty, await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.ContractPrices.Duplicate"));
    }

    #endregion

    #region List

    public virtual IActionResult Index()
    {
        return RedirectToAction(nameof(List));
    }

    /// <summary>
    /// List page (GET): search panel and an empty grid; the grid loads its rows from the POST action below
    /// </summary>
    public virtual async Task<IActionResult> List()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //prepare model
        var model = await _contractPriceModelFactory.PrepareB2BContractPriceSearchModelAsync(new B2BContractPriceSearchModel());

        return View("~/Plugins/Misc.B2BPortal/Views/B2BContractPrice/List.cshtml", model);
    }

    /// <summary>
    /// Grid data (POST, called by DataTables): one page of rows as JSON
    /// </summary>
    [HttpPost]
    public virtual async Task<IActionResult> List(B2BContractPriceSearchModel searchModel)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return await AccessDeniedDataTablesJson();

        //prepare model
        var model = await _contractPriceModelFactory.PrepareB2BContractPriceListModelAsync(searchModel);

        return Json(model);
    }

    #endregion

    #region Create / Edit / Delete

    public virtual async Task<IActionResult> Create()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //prepare model
        var model = await _contractPriceModelFactory.PrepareB2BContractPriceModelAsync(new B2BContractPriceModel(), null);

        return View("~/Plugins/Misc.B2BPortal/Views/B2BContractPrice/Create.cshtml", model);
    }

    [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
    public virtual async Task<IActionResult> Create(B2BContractPriceModel model, bool continueEditing)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //the admin types an email and a SKU: resolve them to entities (field rules are in B2BContractPriceValidator)
        var customer = string.IsNullOrWhiteSpace(model.CustomerEmail) ? null : await _customerService.GetCustomerByEmailAsync(model.CustomerEmail.Trim());
        var product = string.IsNullOrWhiteSpace(model.ProductSku) ? null : await _productService.GetProductBySkuAsync(model.ProductSku.Trim());

        if (customer is null && !string.IsNullOrWhiteSpace(model.CustomerEmail))
            ModelState.AddModelError(nameof(model.CustomerEmail), await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.ContractPrices.CustomerNotFound"));
        if (product is null && !string.IsNullOrWhiteSpace(model.ProductSku))
            ModelState.AddModelError(nameof(model.ProductSku), await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.ContractPrices.ProductNotFound"));
        if (customer is not null && product is not null)
            await ValidateDuplicateAsync(customer.Id, product.Id, model.StoreId, 0);

        if (ModelState.IsValid)
        {
            var contractPrice = new B2BContractPrice
            {
                CustomerId = customer.Id,
                ProductId = product.Id,
                StoreId = model.StoreId,
                Price = model.Price
            };
            await _contractPriceService.InsertContractPriceAsync(contractPrice);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.ContractPrices.Added"));

            if (!continueEditing)
                return RedirectToAction(nameof(List));

            return RedirectToAction(nameof(Edit), new { id = contractPrice.Id });
        }

        //prepare model (excludeProperties = true keeps what the admin posted)
        model = await _contractPriceModelFactory.PrepareB2BContractPriceModelAsync(model, null, true);

        //if we got this far, something failed, redisplay form
        return View("~/Plugins/Misc.B2BPortal/Views/B2BContractPrice/Create.cshtml", model);
    }

    public virtual async Task<IActionResult> Edit(int id)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //try to get a contract price with the specified id
        var contractPrice = await _contractPriceService.GetContractPriceByIdAsync(id);
        if (contractPrice is null)
            return RedirectToAction(nameof(List));

        //prepare model
        var model = await _contractPriceModelFactory.PrepareB2BContractPriceModelAsync(null, contractPrice);

        return View("~/Plugins/Misc.B2BPortal/Views/B2BContractPrice/Edit.cshtml", model);
    }

    [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
    public virtual async Task<IActionResult> Edit(B2BContractPriceModel model, bool continueEditing)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //try to get a contract price with the specified id
        var contractPrice = await _contractPriceService.GetContractPriceByIdAsync(model.Id);
        if (contractPrice is null)
            return RedirectToAction(nameof(List));

        //customer and product stay the same; only the store can create a duplicate
        await ValidateDuplicateAsync(contractPrice.CustomerId, contractPrice.ProductId, model.StoreId, contractPrice.Id);

        if (ModelState.IsValid)
        {
            contractPrice.StoreId = model.StoreId;
            contractPrice.Price = model.Price;
            await _contractPriceService.UpdateContractPriceAsync(contractPrice);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.ContractPrices.Updated"));

            if (!continueEditing)
                return RedirectToAction(nameof(List));

            return RedirectToAction(nameof(Edit), new { id = contractPrice.Id });
        }

        //prepare model
        model = await _contractPriceModelFactory.PrepareB2BContractPriceModelAsync(model, contractPrice, true);

        //if we got this far, something failed, redisplay form
        return View("~/Plugins/Misc.B2BPortal/Views/B2BContractPrice/Edit.cshtml", model);
    }

    [HttpPost]
    public virtual async Task<IActionResult> Delete(int id)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //try to get a contract price with the specified id
        var contractPrice = await _contractPriceService.GetContractPriceByIdAsync(id);
        if (contractPrice is null)
            return RedirectToAction(nameof(List));

        await _contractPriceService.DeleteContractPriceAsync(contractPrice);

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.ContractPrices.Deleted"));

        return RedirectToAction(nameof(List));
    }

    #endregion
}
