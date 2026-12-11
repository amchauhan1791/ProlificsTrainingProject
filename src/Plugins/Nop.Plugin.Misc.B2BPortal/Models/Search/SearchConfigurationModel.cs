using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.B2BPortal.Models.Search;
public record SearchConfigurationModel : BaseNopModel
{
    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Fields.ApplicationId")]
    public string ApplicationId { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Fields.SearchApiKey")]
    public string SearchApiKey { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Fields.AdminApiKey")]
    public string AdminApiKey { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Fields.IndexName")]
    public string IndexName { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Fields.HostOverride")]
    public string HostOverride { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Fields.SearchTimeoutMilliseconds")]
    public int SearchTimeoutMilliseconds { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Fields.MaxHits")]
    public int MaxHits { get; set; }

    //status

    public bool IsActiveSearchProvider { get; set; }

    public string LastIndexedOn { get; set; }

    //test search

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Test.Keywords")]
    public string TestKeywords { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Test.Store")]
    public int TestStoreId { get; set; }

    [NopResourceDisplayName("Plugins.Misc.B2BPortal.Search.Test.CustomerEmail")]
    public string TestCustomerEmail { get; set; }

    public IList<SelectListItem> AvailableStores { get; set; } = new List<SelectListItem>();

    public string TestFilters { get; set; }

    public IList<string> TestResults { get; set; } = new List<string>();

    public string TestError { get; set; }
}
