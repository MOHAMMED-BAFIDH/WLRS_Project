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

        public Task<DataTable> GetAllClaimsByUserIDAsync(int UserID)
        {
            return _ClaimsRepository.GetAllClaimsByUserIDAsync(UserID);
        }

        public async Task<clsClaimsEntities> FindClaimAsync(int ClaimID)
        {
            clsClaimsEntities ClaimsEntities =await _ClaimsRepository.FindAsync(ClaimID);

            ClaimsEntities.ItemsEntities =await _ItemsRepository.FindAsync(ClaimsEntities.ItemID);

            ClaimsEntities.OwnerUsersEntities =await _UsersRepository.FindAsync(ClaimsEntities.OwnerUserID);
            
            if(ClaimsEntities.FinderUserID != null)
                ClaimsEntities.FinderUsersEntities =await _UsersRepository.FindAsync((int)ClaimsEntities.FinderUserID);

            return ClaimsEntities;
        }

        public async Task<bool> AddClaimAsync(clsClaimsEntities ClaimsEntities)
        {
            return await _ClaimsRepository.AddAsync(ClaimsEntities);
        }
        public async Task<bool> IsRequiredByItemIDandOwnerUserIDAsync(int ItemID,int OwnerUserID)
        {
            return await _ClaimsRepository.IsRequiredByItemIDandOwnerUserIDAsync(ItemID, OwnerUserID);
        }

        public async Task<int> GetClaimIDByItemIDAsync(int ItemID)
        {
            return await _ClaimsRepository.GetClaimIDByItemIDAsync(ItemID);
        }

        public async Task<bool> IsExistUserInClaimAsync(int UserID)
        {
            return await _ClaimsRepository.IsExistUserInClaimAsync(UserID);
        }

        public bool SendGmail(int ItemID)
        {
            return false;
        }

        public async Task<bool> DeliveryDoneAsync(int ClaimID)
        {
            return await _ClaimsRepository.DeliveryDoneAsync(ClaimID);
        }

        public async Task<bool> DeliveryOfTheLostAsync(clsClaimsEntities entity, int HubID)
        {
            return await _ClaimsRepository.DeliveryOfTheLostAsync(entity, HubID);
        }

        public async Task<bool> DeliveryConfirmationAsync( int ItemID)
        {
            return await _ClaimsRepository.DeliveryConfirmationAsync(ItemID);
        }

        public bool RequestRefusal(int ClaimID)
        {
            return _ClaimsRepository.RequestRefusal(ClaimID);
        }

       public async Task<enClaimStatus> GetStatusClaimItemAsync(int ItemID)
        {
            return await _ClaimsRepository.GetStatusClaimItemAsync(ItemID);
        }

    }
}
