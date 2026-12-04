using Nop.Plugin.Misc.B2BPortal.Services;
using Nop.Services.ScheduleTasks;

namespace Nop.Plugin.Misc.B2BPortal.Tasks;
public class B2BAccountScheduleTask : IScheduleTask
{
    #region Fields
    protected readonly B2BPortalSettings _b2BPortalSettings;
    protected readonly IB2BAccountSyncService _accountSyncService;
    #endregion

    #region Ctor
    public B2BAccountScheduleTask(B2BPortalSettings b2BPortalSettings, IB2BAccountSyncService accountSyncService)
    {
        _b2BPortalSettings = b2BPortalSettings;
        _accountSyncService = accountSyncService;
    }
    #endregion  

    #region Methods
    /// <summary>
    /// Execute task
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    public async Task ExecuteAsync()
    {
        if (!_b2BPortalSettings.Enabled)
            return;

        await _accountSyncService.SyncAsync();
    }
    #endregion
}
