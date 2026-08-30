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

        public Task <DataTable> GetTrurstedHubsAsync()
        {
            return _TrustedHubsRepository.GetAllAsync();
        }

        public async Task<DataTable> GetTrurstedHubsName()
        {
            return await _TrustedHubsRepository.GetAllHubsNameAsync();
        }

        public async Task<clsTrustedHubsEntities> FindHub(int HubID)
        {
            return await _TrustedHubsRepository.FindAsync(HubID);
        }

        public async Task<bool> Save(clsTrustedHubsEntities trustedHubsEntities)
        {
            switch(trustedHubsEntities.Mode)
            {
                case enMode.AddNew:

                    if(await _TrustedHubsRepository.AddAsync(trustedHubsEntities))
                    {
                        trustedHubsEntities.Mode = enMode.Update;
                        return true;
                    }

                    break;

                case enMode.Update:

                   return await _TrustedHubsRepository.UpdateAsync(trustedHubsEntities);
            }

            return false;
        }

        public async Task<int> GetHubIDByHubName(string hubName)
        {
            return await _TrustedHubsRepository.GetHubIDByHubNameAsync(hubName);
        }

        public async Task<string> GetHubNameByHubID(int HubID)
        {
            return await _TrustedHubsRepository.GetHubNameByHubIDAsync(HubID);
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
