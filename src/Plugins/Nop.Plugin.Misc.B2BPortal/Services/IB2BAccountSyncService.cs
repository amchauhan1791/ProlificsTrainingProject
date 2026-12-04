namespace Nop.Plugin.Misc.B2BPortal.Services;
public interface IB2BAccountSyncService
{
    Task<(int Created, int Updated)> SyncAsync();
}
