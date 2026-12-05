using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Misc.B2BPortal.Factories;
using Nop.Plugin.Misc.B2BPortal.Models.B2BNotice;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Misc.B2BPortal.Components;
public class B2BPortalWidgetViewComponent : NopViewComponent
{
    #region Fields
    protected readonly B2BPortalSettings _b2BPortalSettings;
    protected readonly IB2BAccountService _accountService;
    protected readonly IB2BNoticeService _noticeService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWorkContext _workContext;
    #endregion

    #region Ctor
    public B2BPortalWidgetViewComponent(B2BPortalSettings b2BPortalSettings,
        IB2BAccountService accountService,
        IB2BNoticeService noticeService,
        IStoreContext storeContext,
        IWorkContext workContext)
    {
        _b2BPortalSettings = b2BPortalSettings;
        _accountService = accountService;
        _noticeService = noticeService;
        _storeContext = storeContext;
        _workContext = workContext;
    }
    #endregion

    #region Methods
    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData) 
    {
        //guard to check plugin active/enabled or not
        if (string.IsNullOrEmpty(widgetZone) || !_b2BPortalSettings.Enabled)
            return Content(string.Empty);

        var customer = await _workContext.GetCurrentCustomerAsync();
        if (!await _accountService.CanAccessPortalAsync(customer))
            return Content(string.Empty);

        if (widgetZone == PublicWidgetZones.HeaderLinksBefore)
            return View("~/Plugins/Misc.B2BPortal/Views/Widget/HeaderLink.cshtml");

        if (widgetZone == PublicWidgetZones.HomepageTop)
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var notices = await _noticeService.GetNoticesForStoreAsync(store.Id);
            if (!notices.Any())
                return Content(string.Empty);

            var model = notices.Select(notice => new PortalNoticeModel
            {
                Title = notice.Title,
                Description = notice.Body,
            }).ToList();
            
            return View("~/Plugins/Misc.B2BPortal/Views/Widget/HomepageNotices.cshtml", model);
        }

        return Content(string.Empty);
    }
    #endregion
}
