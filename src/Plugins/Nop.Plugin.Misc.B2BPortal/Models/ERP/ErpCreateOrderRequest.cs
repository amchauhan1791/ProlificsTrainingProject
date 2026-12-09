using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Models.ERP;
public class ErpCreateOrderRequest
{
    public int NopOrderId { get; set; }
    public Guid NopOrderGuid { get; set; }
    public string AccountNumber { get; set; }
    public decimal OrderTotal { get; set; }
    public string Currency { get; set; }
    public List<ErpOrderLine> Items { get; set; } = new List<ErpOrderLine>();
}
