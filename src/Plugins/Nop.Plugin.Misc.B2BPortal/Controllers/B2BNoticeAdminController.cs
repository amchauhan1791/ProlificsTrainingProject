using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Factories;
using Nop.Plugin.Misc.B2BPortal.Models.B2BNotice;
using Nop.Plugin.Misc.B2BPortal.Security;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class B2BNoticeAdminController : BasePluginController
{
    #region Fields

    protected readonly IB2BNoticeModelFactory _noticeModelFactory;
    protected readonly IB2BNoticeService _noticeService;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IPermissionService _permissionService;
    protected readonly IStoreMappingService _storeMappingService;
    protected readonly IStoreService _storeService;

    #endregion

    #region Ctor

    public B2BNoticeAdminController(IB2BNoticeModelFactory noticeModelFactory,
        IB2BNoticeService noticeService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPermissionService permissionService,
        IStoreMappingService storeMappingService,
        IStoreService storeService)
    {
        _noticeModelFactory = noticeModelFactory;
        _noticeService = noticeService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _permissionService = permissionService;
        _storeMappingService = storeMappingService;
        _storeService = storeService;
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Same algorithm as the core TopicController.SaveStoreMappingsAsync
    /// </summary>
    protected virtual async Task SaveStoreMappingsAsync(B2BNotice notice, B2BNoticeModel model)
    {
        notice.LimitedToStores = model.SelectedStoreIds.Any();

        var existingStoreMappings = await _storeMappingService.GetStoreMappingsAsync(notice);
        foreach (var store in await _storeService.GetAllStoresAsync())
        {
            var existing = existingStoreMappings.FirstOrDefault(mapping => mapping.StoreId == store.Id);
            if (model.SelectedStoreIds.Contains(store.Id))
            {
                //new store
                if (existing is null)
                    await _storeMappingService.InsertStoreMappingAsync(notice, store.Id);
            }
            else if (existing is not null)
            {
                //remove store
                await _storeMappingService.DeleteStoreMappingAsync(existing);
            }
        }

        //update the entity AFTER the mappings: its EntityUpdatedEvent clears our per-store cache,
        //so the portal never caches the old store list (the core consumer does not know our cache key)
        await _noticeService.UpdateNoticeAsync(notice);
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
        var model = await _noticeModelFactory.PrepareB2BNoticeSearchModelAsync(new B2BNoticeSearchModel());

        return View("~/Plugins/Misc.B2BPortal/Views/B2BNotice/List.cshtml", model);
    }

    /// <summary>
    /// Grid data (POST, called by DataTables): one page of rows as JSON
    /// </summary>
    [HttpPost]
    public virtual async Task<IActionResult> List(B2BNoticeSearchModel searchModel)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return await AccessDeniedDataTablesJson();

        //prepare model
        var model = await _noticeModelFactory.PrepareB2BNoticeListModelAsync(searchModel);

        return Json(model);
    }

    #endregion

    #region Create / Edit / Delete

    public virtual async Task<IActionResult> Create()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //prepare model
        var model = await _noticeModelFactory.PrepareB2BNoticeModelAsync(new B2BNoticeModel(), null);

        return View("~/Plugins/Misc.B2BPortal/Views/B2BNotice/Create.cshtml", model);
    }

    [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
    public virtual async Task<IActionResult> Create(B2BNoticeModel model, bool continueEditing)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        if (ModelState.IsValid)
        {
            var notice = new B2BNotice
            {
                Title = model.Title,
                Body = model.Body,
                IsActive = model.IsActive,
                DisplayOrder = model.DisplayOrder
            };
            await _noticeService.InsertNoticeAsync(notice);

            //stores
            await SaveStoreMappingsAsync(notice, model);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.Notices.Added"));

            if (!continueEditing)
                return RedirectToAction(nameof(List));

            return RedirectToAction(nameof(Edit), new { id = notice.Id });
        }

        //prepare model (excludeProperties = true keeps what the admin posted, including the selected stores)
        model = await _noticeModelFactory.PrepareB2BNoticeModelAsync(model, null, true);

        //if we got this far, something failed, redisplay form
        return View("~/Plugins/Misc.B2BPortal/Views/B2BNotice/Create.cshtml", model);
    }

    public virtual async Task<IActionResult> Edit(int id)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //try to get a notice with the specified id
        var notice = await _noticeService.GetNoticeByIdAsync(id);
        if (notice is null)
            return RedirectToAction(nameof(List));

        //prepare model
        var model = await _noticeModelFactory.PrepareB2BNoticeModelAsync(null, notice);

        return View("~/Plugins/Misc.B2BPortal/Views/B2BNotice/Edit.cshtml", model);
    }

    [HttpPost, ParameterBasedOnFormName("save-continue", "continueEditing")]
    public virtual async Task<IActionResult> Edit(B2BNoticeModel model, bool continueEditing)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //try to get a notice with the specified id
        var notice = await _noticeService.GetNoticeByIdAsync(model.Id);
        if (notice is null)
            return RedirectToAction(nameof(List));

        if (ModelState.IsValid)
        {
            notice.Title = model.Title;
            notice.Body = model.Body;
            notice.IsActive = model.IsActive;
            notice.DisplayOrder = model.DisplayOrder;

            //stores (also saves the notice, see the utility)
            await SaveStoreMappingsAsync(notice, model);

            _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.Notices.Updated"));

            if (!continueEditing)
                return RedirectToAction(nameof(List));

            return RedirectToAction(nameof(Edit), new { id = notice.Id });
        }

        //prepare model
        model = await _noticeModelFactory.PrepareB2BNoticeModelAsync(model, notice, true);

        //if we got this far, something failed, redisplay form
        return View("~/Plugins/Misc.B2BPortal/Views/B2BNotice/Edit.cshtml", model);
    }

    [HttpPost]
    public virtual async Task<IActionResult> Delete(int id)
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //try to get a notice with the specified id
        var notice = await _noticeService.GetNoticeByIdAsync(id);
        if (notice is null)
            return RedirectToAction(nameof(List));

        //remove the StoreMapping rows too, so no orphans stay in the core table
        foreach (var mapping in await _storeMappingService.GetStoreMappingsAsync(notice))
            await _storeMappingService.DeleteStoreMappingAsync(mapping);

        await _noticeService.DeleteNoticeAsync(notice);

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.Notices.Deleted"));

        return RedirectToAction(nameof(List));
    }

    #endregion
}
