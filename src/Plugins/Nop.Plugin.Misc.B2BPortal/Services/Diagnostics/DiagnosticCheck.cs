namespace Nop.Plugin.Misc.B2BPortal.Services.Diagnostics;

/// <summary>
/// Day 10 - One line on the Diagnostics page: what was checked, the result, and what to do about it
/// </summary>
public class DiagnosticCheck
{
    /// <summary>
    /// Group on the page: Environment, Settings, Scheduled tasks, ERP outbox, Log, Connections
    /// </summary>
    public string Area { get; set; }

    public string Name { get; set; }

    public DiagnosticStatus Status { get; set; }

    /// <summary>
    /// What was found (values, times, counts)
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// Where to look or what to do next; empty when the check is OK
    /// </summary>
    public string Hint { get; set; }

    /// <summary>
    /// Set for a scheduled task that the "Repair" button can fix (full type name of the task)
    /// </summary>
    public string RepairTaskType { get; set; }
}

public enum DiagnosticStatus
{
    Ok,
    Info,
    Warning,
    Error
}
