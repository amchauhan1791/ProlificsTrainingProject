using Nop.Plugin.Misc.B2BPortal.Services.Diagnostics;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Misc.B2BPortal.Models;

/// <summary>
/// Day 10 - Model of the admin "Diagnostics" page
/// </summary>
public record DiagnosticsModel : BaseNopModel
{
    public IList<DiagnosticCheck> Checks { get; set; } = new List<DiagnosticCheck>();

    public bool ConnectionsTested { get; set; }

    public string CheckedOn { get; set; }

    public int ErrorCount => Checks.Count(c => c.Status == DiagnosticStatus.Error);

    public int WarningCount => Checks.Count(c => c.Status == DiagnosticStatus.Warning);
}
