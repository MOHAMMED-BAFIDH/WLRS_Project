using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Interface
{
    public interface IClaimsRepository : IGenericRepository<clsClaimsEntities>
    {
        DataTable GetAllClaimsByUserID(int UserID);

        enClaimStatus GetStatusClaimItem(int ItemID);

        bool IsExistUserInClaim(int UserID);

        bool IsRequiredByItemIDandOwnerUserID(int ItemID,int OwnerUserID);
        bool IsAccptableByItemID(int ItemID, int UserID);
        bool OnDeliveryByItemID(int ItemID, int UserID);
        int GetClaimIDByItemID(int ItemID);
        bool DeliveryOfTheLost(clsClaimsEntities entity, int HubID);
        bool DeliveryConfirmation(int ItemID);
        bool RequestRefusal(int ClaimID);

        bool DeliveryDone(int ClaimID);

        string SendGmail(int ItemID);

    }
}
