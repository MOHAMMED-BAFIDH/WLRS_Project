using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Entities_WLRS
{
    public class clsItemsEntities
    {
        public  enMode Mode {get; set; }
        public int? ItemID { get; set; }
        public int? ItemType { get; set; }
        public string Title { get; set; }
        public string GeneralDescription { get; set; }
        public string ImagePath {  get; set; }
        public DateTime? IncidentDate { get; set; }
        public int? Status { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? UserID { get; set; }
        public int? LocationID { get; set; }
        public int? HubID { get; set; }
        public int? CategoryID { get; set; }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case 1:
                        return "معلن";

                    case 2:
                        return "قيد المطالبة";

                    case 3:
                        return "مودع في نقطة امان";

                    case 4:
                        return "تم الارجاع";

                        default: return "معلن";
                }
            }
        }

    }
}
