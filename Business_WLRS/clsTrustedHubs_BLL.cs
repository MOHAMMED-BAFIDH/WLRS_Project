using DataAccess_WLRS.Interface;
using DataAccess_WLRS.Repositories;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_WLRS
{
    public class clsTrustedHubs_BLL
    {
        private readonly ITrustedHubs _TrustedHubsRepository;

        public clsTrustedHubs_BLL()
        {
            _TrustedHubsRepository = new clsTrustedHubs_DAL();
        }

        public clsTrustedHubs_BLL(ITrustedHubs trustedHubs)
        {
            _TrustedHubsRepository = trustedHubs;
        }

        public DataTable GetTrurstedHubs()
        {
            return _TrustedHubsRepository.GetAll();
        }

        public DataTable GetTrurstedHubsName()
        {
            return _TrustedHubsRepository.GetAllHubsName();
        }

        public clsTrustedHubsEntities FindHub(int HubID)
        {
            return _TrustedHubsRepository.Find(HubID);
        }

        public bool Save(clsTrustedHubsEntities trustedHubsEntities)
        {
            switch(trustedHubsEntities.Mode)
            {
                case enMode.AddNew:

                    if(_TrustedHubsRepository.Add(trustedHubsEntities))
                    {
                        trustedHubsEntities.Mode = enMode.Update;
                        return true;
                    }

                    break;

                case enMode.Update:

                   return _TrustedHubsRepository.Update(trustedHubsEntities);
            }

            return false;
        }

        public int GetHubIDByHubName(string hubName)
        {
            return _TrustedHubsRepository.GetHubIDByHubName(hubName);
        }

        public string GetHubNameByHubID(int HubID)
        {
            return _TrustedHubsRepository.GetHubNameByHubID(HubID);
        }

        public string GetAddressByHubName(string hubName)
        {
            return _TrustedHubsRepository.GetAddressByHubName(hubName) ;
        }

        public string GetContactNumberByHubName(string hubName)
        {
            return _TrustedHubsRepository.GetContactNumberByHubName(hubName);
        }
    }
}
