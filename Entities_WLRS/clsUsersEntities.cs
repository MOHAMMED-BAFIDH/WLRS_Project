using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

   public enum enMode { AddNew = 1, Update = 2 }

namespace Entities_WLRS
{

    public class clsUsersEntities
    {
        public enMode Mode = enMode.AddNew;

        public int? UserID { get; set; }
       public string FirstName { get; set; }
       public string SecondName { get; set; }
       public string ThirdName { get; set; }
       public string LastName { get; set; }
       public string Phone { get; set; }
       public string Email { get; set; }
       public string AreaName { get; set; }
       public int UserRole {  get; set; }        
       public string Password { get; set; }
       public DateTime CreatedAt { get; set; }
        public int? LocationID { get; set; }
        public int? HubID { get; set; }

        public clsLocationEntities LocationsEntities { get; set; }
        public clsTrustedHubsEntities HubsEntities { get; set; }

        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }
        }
    }
}
