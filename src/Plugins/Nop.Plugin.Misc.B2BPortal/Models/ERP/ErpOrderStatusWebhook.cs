using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Models.ERP;
public class ErpOrderStatusWebhook
{
    public string ErpOrderNumber { get; set; }
    public int NopOrderId { get; set; }
    public string Status { get; set; }
    public string TrackingNumber { get; set; }
    public DateTime ChangedOnUtc { get; set; }
}
