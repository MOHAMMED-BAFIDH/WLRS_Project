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
         Task<DataTable> GetAllClaimsByUserIDAsync(int UserID);

         Task<enClaimStatus> GetStatusClaimItemAsync(int ItemID);

        Task<bool> IsExistUserInClaimAsync(int UserID);

        Task<bool> IsRequiredByItemIDandOwnerUserIDAsync(int ItemID,int OwnerUserID);
        bool IsAccptableByItemID(int ItemID, int UserID);
        bool OnDeliveryByItemID(int ItemID, int UserID);
        Task<int> GetClaimIDByItemIDAsync(int ItemID);
        Task<bool> DeliveryOfTheLostAsync(clsClaimsEntities entity, int HubID);
        Task<bool> DeliveryConfirmationAsync(int ItemID);
        bool RequestRefusal(int ClaimID);

        Task<bool> DeliveryDoneAsync(int ClaimID);

        string SendGmail(int ItemID);

    }
}
