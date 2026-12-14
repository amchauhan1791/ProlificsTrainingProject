using System.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Nop.Core.Caching;
using Nop.Core.Configuration;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Logging;
using Nop.Core.Domain.ScheduleTasks;
using Nop.Data;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.ERP;
using Nop.Plugin.Misc.B2BPortal.Services.ERP;
using Nop.Plugin.Misc.B2BPortal.Services.Search;
using Nop.Services.Configuration;
using Nop.Services.Plugins;
using Nop.Services.ScheduleTasks;

namespace Nop.Plugin.Misc.B2BPortal.Services.Diagnostics;

/// <summary>
/// Day 10 - Health checks for the B2B Portal.
/// Every check turns one troubleshooting lesson into code: the same questions a developer asks when
/// "the ERP orders stopped" or "search is slow" - is it configured, did the task run, did it fail, what does the log say?
/// The checks only READ (except the explicit repair/cache actions), so the page is safe to open in production.
/// </summary>
public class B2BDiagnosticsService : IB2BDiagnosticsService
{
    #region Fields

    protected readonly AppSettings _appSettings;
    protected readonly CatalogSettings _catalogSettings;
    protected readonly IAlgoliaClient _algoliaClient;
    protected readonly IErpClient _erpClient;
    protected readonly IPluginService _pluginService;
    protected readonly IRepository<B2BErpOrderExport> _exportRepository;
    protected readonly IRepository<Log> _logRepository;
    protected readonly IScheduleTaskService _scheduleTaskService;
    protected readonly ISettingService _settingService;
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly IWebHostEnvironment _webHostEnvironment;

    #endregion

    #region Ctor

    public B2BDiagnosticsService(AppSettings appSettings,
        CatalogSettings catalogSettings,
        IAlgoliaClient algoliaClient,
        IErpClient erpClient,
        IPluginService pluginService,
        IRepository<B2BErpOrderExport> exportRepository,
        IRepository<Log> logRepository,
        IScheduleTaskService scheduleTaskService,
        ISettingService settingService,
        IStaticCacheManager staticCacheManager,
        IWebHostEnvironment webHostEnvironment)
    {
        _appSettings = appSettings;
        _catalogSettings = catalogSettings;
        _algoliaClient = algoliaClient;
        _erpClient = erpClient;
        _pluginService = pluginService;
        _exportRepository = exportRepository;
        _logRepository = logRepository;
        _scheduleTaskService = scheduleTaskService;
        _settingService = settingService;
        _staticCacheManager = staticCacheManager;
        _webHostEnvironment = webHostEnvironment;
    }

    #endregion

    #region Utilities

    protected static DiagnosticCheck Check(string area, string name, DiagnosticStatus status, string message, string hint = null)
    {
        return new DiagnosticCheck { Area = area, Name = name, Status = status, Message = message, Hint = hint };
    }

    protected static string Ago(DateTime? utc)
    {
        if (!utc.HasValue)
            return "never";

        var span = DateTime.UtcNow - utc.Value;
        if (span.TotalSeconds < 90)
            return $"{span.TotalSeconds:0} s ago";
        if (span.TotalMinutes < 90)
            return $"{span.TotalMinutes:0} min ago";
        if (span.TotalHours < 48)
            return $"{span.TotalHours:0} h ago";

        return $"{span.TotalDays:0} days ago";
    }

    protected virtual async Task AddEnvironmentChecksAsync(List<DiagnosticCheck> checks)
    {
        const string area = "Environment";

        var descriptor = await _pluginService.GetPluginDescriptorBySystemNameAsync<IPlugin>(B2BPortalDefaults.SystemName, LoadPluginsMode.All);
        checks.Add(Check(area, "Plugin version", DiagnosticStatus.Info,
            $"{descriptor?.Version ?? "?"} (installed: {descriptor?.Installed})"));

        //which server answered matters in a web farm: the problem may be on one node only
        var started = Process.GetCurrentProcess().StartTime.ToUniversalTime();
        checks.Add(Check(area, "Server", DiagnosticStatus.Info,
            $"{Environment.MachineName}, environment \"{_webHostEnvironment.EnvironmentName}\", app started {Ago(started)}",
            "A recent start you did not expect = an app pool recycle or a crash: check the Windows event log and logs\\stdout_*.log."));

        var cacheConfig = _appSettings.Get<DistributedCacheConfig>();
        checks.Add(cacheConfig.Enabled
            ? Check(area, "Cache", DiagnosticStatus.Info, $"Distributed cache: {cacheConfig.DistributedCacheType}")
            : Check(area, "Cache", DiagnosticStatus.Info, "In-memory cache only (one server)",
                "Fine for one server. In a web farm every server keeps its own cache: enable DistributedCacheConfig (Day 9)."));
    }

    protected virtual async Task AddSettingChecksAsync(List<DiagnosticCheck> checks)
    {
        const string area = "Settings";

        //default (all stores) values; a store override can still differ, see Configure with the store selector
        var portalSettings = await _settingService.LoadSettingAsync<B2BPortalSettings>();
        var searchSettings = await _settingService.LoadSettingAsync<B2BSearchSettings>();

        checks.Add(portalSettings.Enabled
            ? Check(area, "Portal", DiagnosticStatus.Ok, "Enabled")
            : Check(area, "Portal", DiagnosticStatus.Warning, "Disabled for all stores", "B2B Portal > Configure > Enabled."));

        if (string.IsNullOrWhiteSpace(portalSettings.ErpBaseUrl) || string.IsNullOrWhiteSpace(portalSettings.ErpApiKey))
            checks.Add(Check(area, "ERP", DiagnosticStatus.Error, "ERP base URL or API key is empty", "B2B Portal > Configure > ERP."));
        else
            checks.Add(Check(area, "ERP", DiagnosticStatus.Ok, $"{portalSettings.ErpBaseUrl}, timeout {portalSettings.ErpTimeoutSeconds} s, {portalSettings.ErpRetryCount} retries"));

        //demo keys are fine on a laptop, never in production
        if (_webHostEnvironment.IsProduction() &&
            (portalSettings.ErpApiKey == "hsop_demo-key" || portalSettings.ErpApiKey == "hsop-demo-key" || portalSettings.WebhookApiKey == "hsop-webhook-key"))
        {
            checks.Add(Check(area, "API keys", DiagnosticStatus.Warning, "Production uses the training demo keys",
                "Set real keys (and keep them out of source control)."));
        }

        var providerActive = B2BPortalDefaults.SystemName.Equals(_catalogSettings.ActiveSearchProviderSystemName, StringComparison.InvariantCultureIgnoreCase);
        if (providerActive && !_algoliaClient.IsConfigured)
        {
            //every search throws, nopCommerce falls back to SQL: it "works", only slower, and the log fills up
            checks.Add(Check(area, "Search", DiagnosticStatus.Error, "Algolia is the active search provider but keys or index name are missing",
                "Every store search fails over to the SQL search. Fill in B2B Portal > Search (Algolia) or switch back to the standard search."));
        }
        else if (providerActive && !searchSettings.LastIndexOnUtc.HasValue)
        {
            checks.Add(Check(area, "Search", DiagnosticStatus.Warning, "Algolia is active but the index was never built",
                "Click \"Rebuild index\" on the Search (Algolia) page."));
        }
        else
        {
            checks.Add(Check(area, "Search", DiagnosticStatus.Ok,
                providerActive ? $"Algolia active, index \"{searchSettings.IndexName}\", last indexed {Ago(searchSettings.LastIndexOnUtc)}" : "Standard nopCommerce search"));
        }
    }

    /// <summary>
    /// The states below come from ScheduleTaskRunner (Nop.Services/ScheduleTasks): a task that "does nothing"
    /// is almost always one of them
    /// </summary>
    protected virtual DiagnosticCheck CheckTask(string name, string type, ScheduleTask task)
    {
        const string area = "Scheduled tasks";

        if (task is null)
            return Check(area, name, DiagnosticStatus.Error, "Task row is missing",
                "Reinstall or update the plugin (EnsureScheduleTaskAsync adds it). Restart the app afterwards: task threads are created on startup.");

        if (!task.Enabled)
            return Check(area, name, DiagnosticStatus.Warning, "Disabled",
                "System > Schedule tasks. With \"Stop on error\" ticked, one failure disables the task.");

        //IsTaskAlreadyRunning: no start time but an end time = "started now and not finished" -> skipped forever
        if (!task.LastStartUtc.HasValue && task.LastEndUtc.HasValue)
            return new DiagnosticCheck
            {
                Area = area,
                Name = name,
                Status = DiagnosticStatus.Error,
                Message = $"Never runs: LastStartUtc is empty but LastEndUtc is set ({Ago(task.LastEndUtc)})",
                Hint = "ScheduleTaskRunner.IsTaskAlreadyRunning treats this as \"still running\". Usually caused by editing the ScheduleTask row by hand. Use Repair.",
                RepairTaskType = type
            };

        if (!task.LastStartUtc.HasValue)
            return Check(area, name, DiagnosticStatus.Info, $"Not run yet (every {task.Seconds} s)",
                "Tasks start about a minute after the app starts. \"Run now\" on System > Schedule tasks runs it immediately.");

        //started but no end after the interval: the app was stopped (recycle, deploy) or the task hangs
        if (!task.LastEndUtc.HasValue || task.LastEndUtc < task.LastStartUtc)
        {
            return task.LastStartUtc.Value.AddSeconds(task.Seconds) > DateTime.UtcNow
                ? Check(area, name, DiagnosticStatus.Info, $"Running (started {Ago(task.LastStartUtc)})")
                : new DiagnosticCheck
                {
                    Area = area,
                    Name = name,
                    Status = DiagnosticStatus.Warning,
                    Message = $"Started {Ago(task.LastStartUtc)} and never finished",
                    Hint = "The app stopped during the run (recycle, deploy, crash) or the task hangs. It runs again on its own; look for a timeout in System > Log.",
                    RepairTaskType = type
                };
        }

        //ended, but not successfully: ScheduleTaskRunner logs the exception
        if (!task.LastSuccessUtc.HasValue || task.LastSuccessUtc < task.LastEndUtc)
            return Check(area, name, DiagnosticStatus.Error, $"Last run failed ({Ago(task.LastEndUtc)}), last success {Ago(task.LastSuccessUtc)}",
                $"System > Log, message filter \"{name}\" (\"scheduled task failed with the ... error\"). The entry holds the full exception.");

        //no run for 3 intervals: nothing triggers the tasks (IIS idle timeout, keep-alive task, app not started after a recycle)
        if (task.LastStartUtc.Value.AddSeconds(task.Seconds * 3) < DateTime.UtcNow)
            return Check(area, name, DiagnosticStatus.Warning, $"Late: last run {Ago(task.LastStartUtc)}, interval {task.Seconds} s",
                "Tasks only run while the app runs. In IIS set Idle Time-out = 0 and Start Mode = AlwaysRunning (Day 9 checklist).");

        return Check(area, name, DiagnosticStatus.Ok, $"Last success {Ago(task.LastSuccessUtc)}, every {task.Seconds} s");
    }

    protected virtual async Task AddTaskChecksAsync(List<DiagnosticCheck> checks)
    {
        foreach (var (name, type, _) in B2BPortalDefaults.Diagnostics.Tasks)
            checks.Add(CheckTask(name, type, await _scheduleTaskService.GetTaskByTypeAsync(type)));
    }

    protected virtual async Task AddOutboxChecksAsync(List<DiagnosticCheck> checks)
    {
        const string area = "ERP outbox";

        var failed = await _exportRepository.Table.CountAsync(e => e.StatusId == ErpExportStatus.Failed);
        var stuckSince = DateTime.UtcNow.AddMinutes(-15);
        var oldPending = await _exportRepository.Table.CountAsync(e => e.StatusId == ErpExportStatus.Pending && e.CreatedOnUtc < stuckSince);
        var lastError = await _exportRepository.Table
            .Where(e => e.LastError != null && e.StatusId != ErpExportStatus.Sent)
            .OrderByDescending(e => e.Id)
            .Select(e => e.LastError)
            .FirstOrDefaultAsync();

        checks.Add(failed > 0
            ? Check(area, "Failed orders", DiagnosticStatus.Error, $"{failed} order(s) gave up after {B2BPortalDefaults.OrderExportMaxAttempts} attempts. Last error: {lastError}",
                "Fix the cause, then B2B Portal > ERP orders > Retry.")
            : Check(area, "Failed orders", DiagnosticStatus.Ok, "None"));

        checks.Add(oldPending > 0
            ? Check(area, "Waiting orders", DiagnosticStatus.Warning, $"{oldPending} order(s) pending for more than 15 minutes" + (lastError is null ? string.Empty : $". Last error: {lastError}"),
                "Is the \"send orders to ERP\" task running (see above)? Is the ERP reachable (Test connections)?")
            : Check(area, "Waiting orders", DiagnosticStatus.Ok, "None older than 15 minutes"));
    }

    protected virtual async Task AddLogChecksAsync(List<DiagnosticCheck> checks)
    {
        const string area = "Log (last 24 h)";

        var since = DateTime.UtcNow.AddHours(-24);
        var errors = _logRepository.Table.Where(l => l.CreatedOnUtc >= since && l.LogLevelId >= (int)LogLevel.Error);
        var pluginEntries = _logRepository.Table.Where(l => l.CreatedOnUtc >= since && l.LogLevelId >= (int)LogLevel.Warning &&
            l.ShortMessage.StartsWith(B2BPortalDefaults.Diagnostics.LogPrefix));

        var allErrors = await errors.CountAsync();
        var pluginCount = await pluginEntries.CountAsync();
        var latest = await pluginEntries.OrderByDescending(l => l.Id).Select(l => l.ShortMessage).FirstOrDefaultAsync();

        checks.Add(pluginCount > 0
            ? Check(area, "Plugin warnings and errors", DiagnosticStatus.Warning, $"{pluginCount}. Latest: {latest}",
                $"System > Log, message filter \"{B2BPortalDefaults.Diagnostics.LogPrefix}\". Open an entry for the full exception and the page URL.")
            : Check(area, "Plugin warnings and errors", DiagnosticStatus.Ok, "None"));

        checks.Add(Check(area, "All errors", allErrors > 0 ? DiagnosticStatus.Info : DiagnosticStatus.Ok, allErrors.ToString(),
            allErrors > 0 ? "Errors from nopCommerce and other plugins: System > Log, log level Error." : null));
    }

    protected virtual async Task AddConnectionChecksAsync(List<DiagnosticCheck> checks)
    {
        const string area = "Connections";

        var watch = Stopwatch.StartNew();
        try
        {
            var health = await _erpClient.PingAsync();
            checks.Add(Check(area, "ERP", DiagnosticStatus.Ok, $"{health} ({watch.ElapsedMilliseconds} ms)"));
        }
        catch (ErpException ex)
        {
            checks.Add(Check(area, "ERP", DiagnosticStatus.Error, $"{ex.Message} ({watch.ElapsedMilliseconds} ms)",
                "Is the ERP running? Can THIS server reach it (firewall, proxy, DNS)? Is the API key right (401)?"));
        }

        if (!_algoliaClient.IsConfigured)
        {
            checks.Add(Check(area, "Algolia", DiagnosticStatus.Info, "Not configured"));
            return;
        }

        var searchSettings = await _settingService.LoadSettingAsync<B2BSearchSettings>();
        watch.Restart();
        try
        {
            var response = await _algoliaClient.SearchAsync(searchSettings.IndexName, string.Empty, null, 1);
            checks.Add(Check(area, "Algolia", DiagnosticStatus.Ok, $"Index \"{searchSettings.IndexName}\": {response.NbHits} records ({watch.ElapsedMilliseconds} ms)"));
        }
        catch (AlgoliaException ex)
        {
            checks.Add(Check(area, "Algolia", DiagnosticStatus.Error, $"{ex.Message} ({watch.ElapsedMilliseconds} ms)",
                ex.StatusCode == 404 ? "The index does not exist yet: Rebuild index." : "Check application id and keys (403) and outbound HTTPS from this server."));
        }
    }

    #endregion

    #region Methods

    public virtual async Task<IList<DiagnosticCheck>> RunChecksAsync(bool testConnections)
    {
        var checks = new List<DiagnosticCheck>();

        await AddEnvironmentChecksAsync(checks);
        await AddSettingChecksAsync(checks);
        await AddTaskChecksAsync(checks);
        await AddOutboxChecksAsync(checks);
        await AddLogChecksAsync(checks);
        if (testConnections)
            await AddConnectionChecksAsync(checks);

        return checks;
    }

    public virtual async Task<bool> RepairTaskAsync(string taskType)
    {
        //only the plugin's own tasks: this page is not a general task editor
        if (!B2BPortalDefaults.Diagnostics.Tasks.Any(t => t.Type == taskType))
            return false;

        var task = await _scheduleTaskService.GetTaskByTypeAsync(taskType);
        if (task is null)
            return false;

        //"first run" state: IsTaskAlreadyRunning returns false and the next trigger executes the task
        task.LastStartUtc = null;
        task.LastEndUtc = null;
        await _scheduleTaskService.UpdateTaskAsync(task);

        return true;
    }

    public virtual async Task ClearPluginCacheAsync()
    {
        //every plugin cache key starts with this prefix (B2BPortalDefaults), so one call removes them all
        await _staticCacheManager.RemoveByPrefixAsync(B2BPortalDefaults.Diagnostics.CachePrefix);
    }

    #endregion
}
