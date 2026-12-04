using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Stores;

namespace Nop.Plugin.Misc.B2BPortal.Domain;
public class B2BNotice  :BaseEntity, IStoreMappingSupported
{
    public string Title { get; set; }
    public string Body { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public bool LimitedToStores { get; set; }
    public DateTime CreatedOnUtc { get; set; }
}
