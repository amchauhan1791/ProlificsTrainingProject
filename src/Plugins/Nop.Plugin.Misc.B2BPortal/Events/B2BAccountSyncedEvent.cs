namespace Nop.Plugin.Misc.B2BPortal.Events;
public class B2BAccountSyncedEvent
{
    public B2BAccountSyncedEvent(int createdCount, int updatedCount) 
    {
        CreatedCount = createdCount;
        UpdatedCount = updatedCount;
    }

    public int CreatedCount { get; set; }
    public int UpdatedCount { get; set; }
}
