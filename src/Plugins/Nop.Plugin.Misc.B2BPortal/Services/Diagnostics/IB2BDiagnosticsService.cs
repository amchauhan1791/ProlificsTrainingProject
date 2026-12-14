namespace Nop.Plugin.Misc.B2BPortal.Services.Diagnostics;

/// <summary>
/// Day 10 - Troubleshooting: one place that answers "is the B2B Portal healthy, and if not, where do I look?"
/// </summary>
public interface IB2BDiagnosticsService
{
    /// <summary>
    /// Runs all checks. Connection tests call the ERP and Algolia, so they only run when asked for.
    /// </summary>
    Task<IList<DiagnosticCheck>> RunChecksAsync(bool testConnections);

    /// <summary>
    /// Clears the run times of a plugin task that nopCommerce believes is still running, so the next
    /// run of the task thread executes it again. Returns false when the task is not one of the plugin's tasks.
    /// </summary>
    Task<bool> RepairTaskAsync(string taskType);

    /// <summary>
    /// Removes every cache entry of the plugin (notices, search results, contract prices)
    /// </summary>
    Task ClearPluginCacheAsync();
}
