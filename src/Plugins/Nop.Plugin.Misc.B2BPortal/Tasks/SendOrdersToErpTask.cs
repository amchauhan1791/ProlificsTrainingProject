using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.ScheduleTasks;

namespace Nop.Plugin.Misc.B2BPortal.Tasks.Erp;
public class SendOrdersToErpTask : IScheduleTask
{
    #region Fields
    protected readonly B2BPortalSettings _settings;
    protected readonly IB2BErpOrderExportService _exportService;
    #endregion

    #region Ctor
    public SendOrdersToErpTask(B2BPortalSettings settings,
        IB2BErpOrderExportService exportService) 
    {
        _settings = settings;
        _exportService = exportService;
    }
    #endregion

    public async Task ExecuteAsync()
    {
        if (!_settings.Enabled)
            return;

        await _exportService.SendPendingAsync();
    }
}
