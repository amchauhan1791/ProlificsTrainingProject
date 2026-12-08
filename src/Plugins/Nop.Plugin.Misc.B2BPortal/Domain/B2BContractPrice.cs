using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;

namespace Nop.Plugin.Misc.B2BPortal.Domain;
public class B2BContractPrice : BaseEntity
{
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public int StoreId { get; set; }
    public decimal Price { get; set; }
}
