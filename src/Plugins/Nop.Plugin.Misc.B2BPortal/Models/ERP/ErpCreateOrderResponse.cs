using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Models.ERP;
public class ErpCreateOrderResponse
{
    public string ErpOrderNumber { get; set; }
    public string Status { get; set; }
    public bool Duplicate { get; set; }
}
