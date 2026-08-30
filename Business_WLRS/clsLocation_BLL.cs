using DataAccess_WLRS;
using DataAccess_WLRS.Interface;
using DataAccess_WLRS.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Entities_WLRS;

namespace Business_WLRS
{
    public class clsLocation_BLL
    {

        private readonly ILocationRepository _LocationRepository;

        public clsLocation_BLL()
        {
            _LocationRepository = new clsLocation_DAL();
        }

        public clsLocation_BLL(ILocationRepository LocationRepository)
        {
            _LocationRepository = LocationRepository;
        }

        public  Task<DataTable> GetAllDistrictAsync()
        {
            return _LocationRepository.GetAllDistrictAsync();
        }

        public async Task<clsLocationEntities> FindLocatioAsync(int LocationID)
        {
            return await _LocationRepository.FindAsync(LocationID);
        }

        public async Task<int?> GetLocationIDByLocationNameAsync(string locationName)
        {
            return await _LocationRepository.GetLocationIDByLocationNameAsync(locationName);
        }

        public async Task<string> GetLocationNameByLocationIDAsync(int LocationID)
        {
            return await _LocationRepository.GetLocationNameByLocationIDAsync(LocationID);
        }

    }
}
