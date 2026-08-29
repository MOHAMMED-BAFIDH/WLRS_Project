using DataAccess_WLRS;
using DataAccess_WLRS.Interface;
using DataAccess_WLRS.Repositories;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Business_WLRS
{
    public class clsClaim_BLL
    {

        private readonly IClaimsRepository _ClaimsRepository;
        private readonly IUsersRepository _UsersRepository;
        private readonly IItemsRepository _ItemsRepository;

        public clsClaim_BLL()
        {
            _ClaimsRepository = new clsClaim_DAL();
            _UsersRepository = new ClsUsers_DAL();
            _ItemsRepository = new clsItems_DAL();
        }

        public clsClaim_BLL(IClaimsRepository claimsRepository,
            IUsersRepository UsersRepository,
            IItemsRepository ItemsRepository
            )
        {
            _ClaimsRepository = claimsRepository;
            _UsersRepository = UsersRepository;
            _ItemsRepository = ItemsRepository;
        }

        public DataTable GetAllClaimsByUserID(int UserID)
        {
            return _ClaimsRepository.GetAllClaimsByUserID(UserID);
        }

        public clsClaimsEntities FindClaim(int ClaimID)
        {
            clsClaimsEntities ClaimsEntities = _ClaimsRepository.Find(ClaimID);

            ClaimsEntities.ItemsEntities = _ItemsRepository.Find(ClaimsEntities.ItemID);

            ClaimsEntities.OwnerUsersEntities = _UsersRepository.Find(ClaimsEntities.OwnerUserID);
            
            if(ClaimsEntities.FinderUserID != null)
                ClaimsEntities.FinderUsersEntities = _UsersRepository.Find((int)ClaimsEntities.FinderUserID);

            return ClaimsEntities;
        }

        public bool AddClaim(clsClaimsEntities ClaimsEntities)
        {
            return _ClaimsRepository.Add(ClaimsEntities);
        }
        public bool IsRequiredByItemIDandOwnerUserID(int ItemID,int OwnerUserID)
        {
            return _ClaimsRepository.IsRequiredByItemIDandOwnerUserID(ItemID, OwnerUserID);
        }

        public int GetClaimIDByItemID(int ItemID)
        {
            return _ClaimsRepository.GetClaimIDByItemID(ItemID);
        }

        public bool IsExistUserInClaim(int UserID)
        {
            return _ClaimsRepository.IsExistUserInClaim(UserID);
        }

        public bool SendGmail(int ItemID)
        {
            return false;
        }

        public bool DeliveryDone(int ClaimID)
        {
            return _ClaimsRepository.DeliveryDone(ClaimID);
        }

        public bool DeliveryOfTheLost(clsClaimsEntities entity, int HubID)
        {
            return _ClaimsRepository.DeliveryOfTheLost(entity, HubID);
        }

        public bool DeliveryConfirmation( int ItemID)
        {
            return _ClaimsRepository.DeliveryConfirmation(ItemID);
        }

        public bool RequestRefusal(int ClaimID)
        {
            return _ClaimsRepository.RequestRefusal(ClaimID);
        }

       public enClaimStatus GetStatusClaimItem(int ItemID)
        {
            return _ClaimsRepository.GetStatusClaimItem(ItemID);
        }

    }
}
