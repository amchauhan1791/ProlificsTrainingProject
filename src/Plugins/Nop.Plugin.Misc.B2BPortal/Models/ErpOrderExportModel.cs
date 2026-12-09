using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Models;
public record ErpOrderExportModel
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string CustomOrderNumber { get; set; }

    public string ErpAccountNumber { get; set; }

    public int StatusId { get; set; }

    public string StatusName { get; set; }

    public int Attempts { get; set; }

    public DateTime? NextAttemptOnUtc { get; set; }

    public string LastError { get; set; }

    public string ErpOrderNumber { get; set; }

    public string ErpStatus { get; set; }

    public string TrackingNumber { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime? ErpStatusChangedOnUtc { get; set; }
}
