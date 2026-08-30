using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Interface
{
    public interface ILocationRepository : IGenericRepository<clsLocationEntities>
    {
       Task <DataTable> GetAllDistrictAsync();
        Task<int?> GetLocationIDByLocationNameAsync(string locationName);
        Task<string> GetLocationNameByLocationIDAsync(int LocationID);
    }
}
