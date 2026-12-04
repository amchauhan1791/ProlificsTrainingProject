using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.B2BPortal.Models.B2BNotice;
public record B2BNoticeSearchModel : BaseSearchModel
{
    #region Ctor

    public B2BNoticeSearchModel()
    {
        AvailableStores = new List<SelectListItem>();
        AvailableActiveOptions = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.List.SearchKeywords")]
    public string SearchKeywords { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.List.SearchStore")]
    public int SearchStoreId { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    public bool HideStoresList { get; set; }

    /// <summary>
    /// 0 - all; 1 - active only; 2 - inactive only
    /// </summary>
    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.List.SearchIsActive")]
    public int SearchIsActiveId { get; set; }

    public IList<SelectListItem> AvailableActiveOptions { get; set; }

    #endregion
}
