using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities_WLRS
{
    public class clsTrustedHubsEntities
    {
        public enMode Mode = enMode.AddNew;
        public int HubID { get; set; }
        public string HubName { get; set; }
        public string AddressDetails { get; set; }
        public string ContactNumber { get; set; }
    }
}
