using Nop.Core;
using Nop.Plugin.Misc.B2BPortal.Domain;

namespace Nop.Plugin.Misc.B2BPortal.Services;
public interface IB2BNoticeService
{
    Task<IList<B2BNotice>> GetNoticesForStoreAsync(int storeId);

    Task<IPagedList<B2BNotice>> SearchNoticesAsync(string keywords = null,
        int storeId = 0,bool? isActive = null,int pageIndex = 0,int pageSize = int.MaxValue);

    Task<B2BNotice> GetNoticeByIdAsync(int noticeId);

    Task InsertNoticeAsync(B2BNotice notice);

    Task UpdateNoticeAsync(B2BNotice notice);
    Task DeleteNoticeAsync(B2BNotice notice);
}
