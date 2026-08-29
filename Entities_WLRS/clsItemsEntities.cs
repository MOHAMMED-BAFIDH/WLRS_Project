using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities_WLRS
{
    public enum enItemStatus
    {
        Punlished = 1,//معلن
        PendingDeposit = 2,// قيد التسليم للمركز
        Deposited = 3,// مودع بالمركز
        Deliverd =4//تم التسليم للمالك
    }

    public enum enItemType
    {
        Lost = 0,//مفقود
        Found =1//معثور علية
    }

    public class clsItemsEntities
    {
        public  enMode Mode {get; set; }
        public enItemStatus Status {get; set; }
        public enItemType ItemType { get; set; }
        public int? ItemID { get; set; }
        //public int? ItemType { get; set; }
        public string Title { get; set; }
        public string GeneralDescription { get; set; }
        public DateTime? IncidentDate { get; set; }
       // public int? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UserID { get; set; }
        public int? LocationID { get; set; }
        public int? HubID { get; set; }
        public int? CategoryID { get; set; }

        public clsUsersEntities OwnerUsersEntities { get; set; }
        public clsUsersEntities FinderUsersEntities { get; set; }
        public clsCategoriesEntities CategoriesEntities { get; set; }
        public clsTrustedHubsEntities HubsEntities { get; set; }
        public clsLocationEntities LocationEntities { get; set; }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case enItemStatus.Punlished:
                        return "معلن";

                    case enItemStatus.PendingDeposit:
                        return "قيد التسليم للنقطة";

                    case enItemStatus.Deposited:
                        return "مودع في نقطة امان";

                    case enItemStatus.Deliverd:
                        return "تم الارجاع";

                        default: return "معلن";
                }
            }
        }

    }
}
