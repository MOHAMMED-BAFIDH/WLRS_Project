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

        public  DataTable GetAllDistrict()
        {
            return _LocationRepository.GetAllDistrict();
        }

        public clsLocationEntities FindLocatio(int LocationID)
        {
            return _LocationRepository.Find(LocationID);
        }

        public int? GetLocationIDByLocationName(string locationName)
        {
            return _LocationRepository.GetLocationIDByLocationName(locationName);
        }

        public string GetLocationNameByLocationID(int LocationID)
        {
            return _LocationRepository.GetLocationNameByLocationID(LocationID);
        }

    }
}
