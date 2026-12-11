using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Plugin.Misc.B2BPortal.Services.Search;
using Nop.Services.ScheduleTasks;

namespace Nop.Plugin.Misc.B2BPortal.Tasks;
public class UpdateSearchIndexTask : IScheduleTask
{
    #region Fields
    protected readonly B2BPortalSettings _settings;
    protected readonly IAlgoliaClient _algoliaClient;
    protected readonly IB2BSearchIndexService _b2BSearchIndexService;
    #endregion

    #region Ctor
    public UpdateSearchIndexTask(B2BPortalSettings settings,
        IAlgoliaClient algoliaClient,
        IB2BSearchIndexService b2BSearchIndexService)
    {
        _settings = settings;
        _algoliaClient = algoliaClient;
        _b2BSearchIndexService = b2BSearchIndexService;
    }
    #endregion

    public async Task ExecuteAsync()
    {
        if (!_settings.Enabled && !_algoliaClient.IsConfigured)
            return;

        await _b2BSearchIndexService.UpdateChangedProductsAsync();
    }
}
