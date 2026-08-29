using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Entities_WLRS
{
    public enum enClaimStatus
    {
        None =0,
        Hanging = 1,
        Acceptable = 2,
        Unacceptable = 3
    }
    public class clsClaimsEntities
    {
        public enMode Mode { get; set; }
        public enClaimStatus Status { get; set; }
        public int ClaimID { get; set; }
        public string ClaimerDetails {  get; set; }
        public string ClaimCode { get; set; }
       // public int Status { get; set; }
        public DateTime Date {  get; set; }
        public int OwnerUserID { get; set; }
        public int? FinderUserID { get; set; }
        public int ItemID { get; set; }

        public clsUsersEntities OwnerUsersEntities {  get; set; }
        public clsUsersEntities FinderUsersEntities { get; set; }
        public clsItemsEntities ItemsEntities { get; set; }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case enClaimStatus.Hanging:
                        return "معلق";

                    case enClaimStatus.Acceptable:
                        return "مقبول";

                    case enClaimStatus.Unacceptable:
                        return "مرفوض";

                        default: return "معلق";
                }
            }
        }

    }
}