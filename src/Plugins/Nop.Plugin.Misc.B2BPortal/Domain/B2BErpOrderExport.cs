using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;

namespace Nop.Plugin.Misc.B2BPortal.Domain;
public class B2BErpOrderExport : BaseEntity
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public int StoreId { get; set; }
    public string ErpAccountNumber { get; set; }
    public int StatusId { get; set; }
    public int Attempts { get; set; }
    public DateTime? NextAttemptOnUtc { get; set; }
    public string LastError { get; set; }
    public string ErpOrderNumber { get; set; }
    public string ErpStatus { get; set; }
    public string TrackingNumber { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime? SentOnUtc { get; set; }
    public DateTime? ErpStatusChangedOnUtc { get; set; }
}

public static class ErpExportStatus 
{
    public const int Pending = 0;
    public const int Sent = 10;
    public const int Failed = 200;

    public static string GetName(int statusId) => statusId switch
    {
        Pending => "Pending",
        Sent => "Sent",
        Failed => "Failed",
        _ => statusId.ToString()
    };
}
