using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.B2BPortal;
public class B2BSearchSettings : ISettings
{
    public string ApplicationId { get; set; }
    public string SearchApiKey { get; set; }
    public string AdminApiKey { get; set; }
    public string IndexName { get; set; }
    public string HostOverride { get; set; }

    public int SearchTimeoutMilliseconds { get; set; }
    public int MaxHits { get; set; }
    public DateTime? LastIndexOnUtc { get; set; }
}
