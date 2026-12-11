using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Services.Search;
public interface IB2BSearchIndexService
{
    Task<int> RebuildIndexAsync();

    Task<(int Updated, int Deleted)> UpdateChangedProductsAsync();

    Task DeleteProductsAsync(IList<int> productIds);
}
