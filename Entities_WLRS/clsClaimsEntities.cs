using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Entities_WLRS
{
    public class clsClaimsEntities
    {
        public enMode Mode { get; set; }

        public int ClaimID { get; set; }
        public string ClaimerDetails {  get; set; }
        public string ClaimCode { get; set; }
        public short Status { get; set; }
        public DateTime Date {  get; set; }
        public int UserID { get; set; }
        public int ItemID { get; set; }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case 0:
                        return "معلق";

                    case 1:
                        return "مقبول";

                    case 2:
                        return "مرفوض";

                        default: return "معلق";
                }
            }
        }

    }
}