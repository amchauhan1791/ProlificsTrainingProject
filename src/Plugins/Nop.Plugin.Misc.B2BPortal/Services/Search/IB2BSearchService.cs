using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.Misc.B2BPortal.Services.Search;
public interface IB2BSearchService
{
    Task<List<int>> SearchForCurrentCustomerAsync(string keywords, bool isLocalized);

    Task<List<int>> SearchAsync(string keywords, bool isLocalized, int storeId, IList<int> customerRoleIds);

    string BuildFilters(int storeId, IList<int> customerRoleIds);
}
