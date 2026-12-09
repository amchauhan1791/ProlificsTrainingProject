using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Models.ERP;
public class ErpException : Exception
{
    public ErpException(string message, int? statusCode, bool isTransient, Exception innerException = null) : base(message, innerException)
    {
        StatusCode = statusCode;
        IsTransient = isTransient;
    }
    public int? StatusCode { get; set; }
    public bool IsTransient { get; set; }
}
