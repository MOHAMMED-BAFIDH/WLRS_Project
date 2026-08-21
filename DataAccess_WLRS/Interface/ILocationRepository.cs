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
        DataTable GetAllDistrict();
        int? GetLocationIDByLocationName(string locationName);
        string GetLocationNameByLocationID(int LocationID);
    }
}
