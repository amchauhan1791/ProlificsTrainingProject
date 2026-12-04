using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.B2BPortal.Models.B2BNotice;
public record B2BNoticeModel : BaseNopEntityModel, IStoreMappingSupportedModel
{
    #region Ctor

    public B2BNoticeModel()
    {
        SelectedStoreIds = new List<int>();
        AvailableStores = new List<SelectListItem>();
    }

    #endregion

    #region Properties

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.Fields.Title")]
    public string Title { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.Fields.Body")]
    public string Body { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.Fields.IsActive")]
    public bool IsActive { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.Fields.DisplayOrder")]
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Creation date, converted to the admin's time zone by the factory (read-only)
    /// </summary>
    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.Fields.CreatedOn")]
    public DateTime? CreatedOn { get; set; }

    //store mapping
    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Notices.Fields.LimitedToStores")]
    public IList<int> SelectedStoreIds { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; }

    #endregion
}
