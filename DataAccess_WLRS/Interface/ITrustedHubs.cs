using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Interface
{
    public interface ITrustedHubs :IGenericRepository<clsTrustedHubsEntities>
    {
        DataTable GetAllHubsName();

        int GetHubIDByHubName(string hubName);
        string GetHubNameByHubID(int HubID);
        string GetAddressByHubName(string hubName);

        string GetContactNumberByHubName(string hubName);

    }
}
