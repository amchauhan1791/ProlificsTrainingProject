using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.B2BNotice;

namespace Nop.Plugin.Misc.B2BPortal.Factories;
public interface IB2BNoticeModelFactory
{
    Task<B2BNoticeSearchModel> PrepareB2BNoticeSearchModelAsync(B2BNoticeSearchModel searchModel);

    Task<B2BNoticeListModel> PrepareB2BNoticeListModelAsync(B2BNoticeSearchModel searchModel);

    Task<B2BNoticeModel> PrepareB2BNoticeModelAsync(B2BNoticeModel model, B2BNotice notice, bool excludeProperties = false);
}
