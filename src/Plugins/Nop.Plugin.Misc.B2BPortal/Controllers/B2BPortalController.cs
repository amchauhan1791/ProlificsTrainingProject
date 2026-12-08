using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Misc.B2BPortal.Security;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.Customers;
using Nop.Services.Security;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.Misc.B2BPortal.Controllers;
public class B2BPortalController : BasePluginController
{
    #region Fields

    protected readonly B2BPortalSettings _b2bPortalSettings;
    protected readonly IB2BAccountService _b2bAccountService;
    protected readonly ICustomerService _customerService;
    protected readonly IPermissionService _permissionService;
    protected readonly IWorkContext _workContext;

    #endregion

    #region Ctor

    public B2BPortalController(B2BPortalSettings b2bPortalSettings,
        IB2BAccountService b2bAccountService,
        ICustomerService customerService,
        IPermissionService permissionService,
        IWorkContext workContext)
    {
        _b2bPortalSettings = b2bPortalSettings;
        _b2bAccountService = b2bAccountService;
        _customerService = customerService;
        _permissionService = permissionService;
        _workContext = workContext;
    }

    #endregion

    #region Methods

    public async Task<IActionResult> Index()
    {
        if (!await _permissionService.AuthorizeAsync(B2BPermissionProvider.ManageB2BPortal))
            return AccessDeniedView();

        //disabled in this store: behave as if the page does not exist
        if (!_b2bPortalSettings.Enabled)
            return NotFound();

        var customer = await _workContext.GetCurrentCustomerAsync();

        //guests are sent to the login page and come back here afterwards
        if (!await _customerService.IsRegisteredAsync(customer))
            return Challenge();

        if (!await _b2bAccountService.CanAccessPortalAsync(customer))
            return View("~/Plugins/Misc.B2BPortal/Views/NoAccess.cshtml");

        var model = await _b2bAccountService.GetAccountSummaryAsync(customer);

        return View("~/Plugins/Misc.B2BPortal/Views/Index.cshtml", model);
    }

    #endregion
}
