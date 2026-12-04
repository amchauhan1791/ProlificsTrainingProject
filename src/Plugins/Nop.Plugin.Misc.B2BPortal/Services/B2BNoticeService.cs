using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Data;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Services.Stores;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public class B2BNoticeService : IB2BNoticeService
{
    #region Fields

    protected readonly IRepository<B2BNotice> _noticeRepository;
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly IStoreMappingService _storeMappingService;

    #endregion

    #region Ctor

    public B2BNoticeService(IRepository<B2BNotice> noticeRepository,
        IStaticCacheManager staticCacheManager,
        IStoreMappingService storeMappingService)
    {
        _noticeRepository = noticeRepository;
        _staticCacheManager = staticCacheManager;
        _storeMappingService = storeMappingService;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Gets active notices visible in a store (store mapping applied, cached per store)
    /// </summary>
    /// <param name="storeId">Store identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the notices
    /// </returns>
    public virtual async Task<IList<B2BNotice>> GetNoticesForStoreAsync(int storeId)
    {
        //the store id is PART OF THE KEY: store 1 and store 2 get separate cache entries
        //key: Nop.plugins.b2bportal.notices.bystore.{storeId}
        var cacheKey = _staticCacheManager.PrepareKeyForDefaultCache(B2BPortalDefaults.NoticesByStoreCacheKey, storeId);

        return await _staticCacheManager.GetAsync(cacheKey, async () =>
        {
            var query = _noticeRepository.Table.Where(notice => notice.IsActive);

            //core helper: keeps notices with LimitedToStores = false, or mapped to this store
            //(does nothing when storeId = 0 or CatalogSettings.IgnoreStoreLimitations = true)
            query = await _storeMappingService.ApplyStoreMapping(query, storeId);

            return await query
                .OrderBy(notice => notice.DisplayOrder)
                .ThenByDescending(notice => notice.CreatedOnUtc)
                .ToListAsync();
        });
    }

    /// <summary>
    /// Searches notices one page at a time (used by the admin grid; no cache)
    /// </summary>
    /// <param name="keywords">Title or text (contains); null to load all records</param>
    /// <param name="storeId">Store identifier; 0 to load all records</param>
    /// <param name="isActive">true - active only; false - inactive only; null to load all records</param>
    /// <param name="pageIndex">Page index</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the notices
    /// </returns>
    public virtual async Task<IPagedList<B2BNotice>> SearchNoticesAsync(string keywords = null,
        int storeId = 0,
        bool? isActive = null,
        int pageIndex = 0,
        int pageSize = int.MaxValue)
    {
        //async overload of GetAllPagedAsync: ApplyStoreMapping is async; still COUNT + one page in SQL
        return await _noticeRepository.GetAllPagedAsync(async query =>
        {
            if (!string.IsNullOrWhiteSpace(keywords))
            {
                var text = keywords.Trim();
                query = query.Where(notice => notice.Title.Contains(text) || notice.Body.Contains(text));
            }

            if (isActive.HasValue)
                query = query.Where(notice => notice.IsActive == isActive.Value);

            //same store filter as the core topic list: "all stores" notices + notices mapped to the store
            query = await _storeMappingService.ApplyStoreMapping(query, storeId);

            return query
                .OrderBy(notice => notice.DisplayOrder)
                .ThenByDescending(notice => notice.CreatedOnUtc);
        }, pageIndex, pageSize);
    }

    /// <summary>
    /// Gets a notice
    /// </summary>
    /// <param name="noticeId">Notice identifier</param>
    /// <returns>
    /// A task that represents the asynchronous operation
    /// The task result contains the notice; null when it does not exist
    /// </returns>
    public virtual async Task<B2BNotice> GetNoticeByIdAsync(int noticeId)
    {
        //"cache => default" = default entity cache key (Nop.b2bnotice.byid.{id}), cleared by B2BNoticeCacheEventConsumer
        return await _noticeRepository.GetByIdAsync(noticeId, cache => default);
    }

    /// <summary>
    /// Inserts a notice
    /// </summary>
    /// <param name="notice">Notice</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task InsertNoticeAsync(B2BNotice notice)
    {
        ArgumentNullException.ThrowIfNull(notice);

        notice.CreatedOnUtc = DateTime.UtcNow;
        await _noticeRepository.InsertAsync(notice);
    }

    /// <summary>
    /// Updates a notice
    /// </summary>
    /// <param name="notice">Notice</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task UpdateNoticeAsync(B2BNotice notice)
    {
        ArgumentNullException.ThrowIfNull(notice);

        await _noticeRepository.UpdateAsync(notice);
    }

    /// <summary>
    /// Deletes a notice
    /// </summary>
    /// <param name="notice">Notice</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    public virtual async Task DeleteNoticeAsync(B2BNotice notice)
    {
        ArgumentNullException.ThrowIfNull(notice);

        await _noticeRepository.DeleteAsync(notice);
    }

    #endregion
}
