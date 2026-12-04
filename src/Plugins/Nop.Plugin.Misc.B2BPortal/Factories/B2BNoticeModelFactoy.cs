using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.B2BNotice;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Web.Areas.Admin.Factories;
using Nop.Web.Framework.Extensions;
using Nop.Web.Framework.Factories;
using Nop.Web.Framework.Models.Extensions;

namespace Nop.Plugin.Misc.B2BPortal.Factories;
public class B2BNoticeModelFactory : IB2BNoticeModelFactory
{
    #region Fields

    protected readonly IB2BNoticeService _noticeService;
    protected readonly IBaseAdminModelFactory _baseAdminModelFactory;
    protected readonly IDateTimeHelper _dateTimeHelper;
    protected readonly ILocalizationService _localizationService;
    protected readonly IStoreMappingSupportedModelFactory _storeMappingSupportedModelFactory;

    #endregion

    #region Ctor

    public B2BNoticeModelFactory(IB2BNoticeService noticeService,
        IBaseAdminModelFactory baseAdminModelFactory,
        IDateTimeHelper dateTimeHelper,
        ILocalizationService localizationService,
        IStoreMappingSupportedModelFactory storeMappingSupportedModelFactory)
    {
        _noticeService = noticeService;
        _baseAdminModelFactory = baseAdminModelFactory;
        _dateTimeHelper = dateTimeHelper;
        _localizationService = localizationService;
        _storeMappingSupportedModelFactory = storeMappingSupportedModelFactory;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Prepare notice search model (search panel + grid settings)
    /// </summary>
    /// <param name="searchModel">Notice search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the notice search model
    /// </returns>
    public virtual async Task<B2BNoticeSearchModel> PrepareB2BNoticeSearchModelAsync(B2BNoticeSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //prepare available stores (the shared admin factory adds the "All" item with value 0)
        await _baseAdminModelFactory.PrepareStoresAsync(searchModel.AvailableStores);

        //no point in a store filter when there is only one store
        searchModel.HideStoresList = searchModel.AvailableStores.SelectionIsNotPossible();

        //prepare "active" filter (0 - all; 1 - active only; 2 - inactive only)
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "0",
            Text = await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.Notices.List.SearchIsActive.All")
        });
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "1",
            Text = await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.Notices.List.SearchIsActive.ActiveOnly")
        });
        searchModel.AvailableActiveOptions.Add(new SelectListItem
        {
            Value = "2",
            Text = await _localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.Notices.List.SearchIsActive.InactiveOnly")
        });

        //prepare page parameters (page size from AdminAreaSettings)
        searchModel.SetGridPageSize();

        return searchModel;
    }

    /// <summary>
    /// Prepare paged notice list model (one page of grid rows)
    /// </summary>
    /// <param name="searchModel">Notice search model</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the notice list model
    /// </returns>
    public virtual async Task<B2BNoticeListModel> PrepareB2BNoticeListModelAsync(B2BNoticeSearchModel searchModel)
    {
        ArgumentNullException.ThrowIfNull(searchModel);

        //get notices (grid pages are 1-based, IPagedList is 0-based)
        var notices = await _noticeService.SearchNoticesAsync(keywords: searchModel.SearchKeywords,
            storeId: searchModel.SearchStoreId,
            isActive: searchModel.SearchIsActiveId == 0 ? null : searchModel.SearchIsActiveId == 1,
            pageIndex: searchModel.Page - 1,
            pageSize: searchModel.PageSize);

        //prepare grid model
        var model = await new B2BNoticeListModel().PrepareToGridAsync(searchModel, notices, () =>
        {
            return notices.SelectAwait(async notice =>
            {
                //fill in model values from the entity;
                //"Body" is left out on purpose: the grid does not show it (same optimization as the core topic list)
                return new B2BNoticeModel
                {
                    Id = notice.Id,
                    Title = notice.Title,
                    IsActive = notice.IsActive,
                    DisplayOrder = notice.DisplayOrder,
                    CreatedOn = await _dateTimeHelper.ConvertToUserTimeAsync(notice.CreatedOnUtc, DateTimeKind.Utc)
                };
            });
        });

        return model;
    }

    /// <summary>
    /// Prepare notice model
    /// </summary>
    /// <param name="model">Notice model; pass null to build it from the entity</param>
    /// <param name="notice">Notice; null for a new one</param>
    /// <param name="excludeProperties">Whether to exclude populating of some properties of model (keeps posted values)</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the notice model
    /// </returns>
    public virtual async Task<B2BNoticeModel> PrepareB2BNoticeModelAsync(B2BNoticeModel model, B2BNotice notice, bool excludeProperties = false)
    {
        if (notice is not null)
        {
            //fill in model values from the entity
            if (model is null)
            {
                model = new B2BNoticeModel
                {
                    Id = notice.Id,
                    Title = notice.Title,
                    Body = notice.Body,
                    IsActive = notice.IsActive,
                    DisplayOrder = notice.DisplayOrder
                };
            }

            //read-only value, always from the entity (it is not posted back)
            model.CreatedOn = await _dateTimeHelper.ConvertToUserTimeAsync(notice.CreatedOnUtc, DateTimeKind.Utc);
        }

        //set default values for the new model
        if (notice is null)
        {
            model ??= new B2BNoticeModel();

            if (!excludeProperties)
            {
                model.IsActive = true;
                model.DisplayOrder = 1;
            }
        }

        //prepare model stores: AvailableStores always; SelectedStoreIds from StoreMapping unless the posted selection is kept
        await _storeMappingSupportedModelFactory.PrepareModelStoresAsync(model, notice, excludeProperties);

        return model;
    }

    #endregion
}
