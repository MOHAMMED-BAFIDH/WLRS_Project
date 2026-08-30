using DataAccess_WLRS;
using DataAccess_WLRS.Interface;
using DataAccess_WLRS.Repositories;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WLRS_Project;

namespace Business_WLRS
{
    public class clsItems_BLL
    {
        private readonly IItemsRepository _ItemRepository;
        private readonly IUsersRepository _UsersRepository;
        private readonly ICategoriesRepository _CategoriesRepository;
        private readonly ITrustedHubs _TrustedHubs;
        private readonly ILocationRepository _LocationRepository;

        public clsItems_BLL()
        {
            _ItemRepository = new clsItems_DAL();
            _UsersRepository = new ClsUsers_DAL();
            _CategoriesRepository = new clsCategories_DAL();
            _TrustedHubs = new clsTrustedHubs_DAL();
            _LocationRepository= new clsLocation_DAL();
        }

        public clsItems_BLL(IItemsRepository ItemsRepository,
            IUsersRepository UsersRepository,
            ICategoriesRepository CategoriesRepository,
            ITrustedHubs TrustedHubs,
            ILocationRepository LocationRepository            
            )
        {
            _ItemRepository = ItemsRepository;
            _UsersRepository = UsersRepository;
            _CategoriesRepository = CategoriesRepository;
            _TrustedHubs = TrustedHubs;
            _LocationRepository = LocationRepository;
        }

        public  Task<DataTable> GetItems(int PageNumber)
        {
            return _ItemRepository.GetAllAsync(PageNumber);
        }
        public Task<DataTable> GetWaitingItems(int HubID)
        {
            return _ItemRepository.GetWaitingItemsAsync(HubID);
        }

        public Task<DataTable> GetDepositItems(int HubID)
        {
            return _ItemRepository.GetDepositItemsAsync(HubID);
        }

       public async Task< DataTable>  InfoPickupandLostAsync(int ItemID)
        {
            return await _ItemRepository.InfoPickupandLostAsync(ItemID);
        }
       
        public int GetTotalItems()
        {
            return _ItemRepository.GetTotalItems();
        }

        public async Task<clsItemsEntities> FindItemAsync(int itemID)
        {
            clsItemsEntities ItemsEntities =await _ItemRepository.FindAsync(itemID);

            ItemsEntities.FinderUsersEntities = await _UsersRepository.FindAsync((int)ItemsEntities.UserID);
            ItemsEntities.CategoriesEntities = await _CategoriesRepository.FindAsync((int)ItemsEntities.CategoryID);

            if (ItemsEntities.HubID != null)
                ItemsEntities.HubsEntities = await _TrustedHubs.FindAsync((int)ItemsEntities.HubID);

            ItemsEntities.LocationEntities = await _LocationRepository.FindAsync((int)ItemsEntities.LocationID);

            return ItemsEntities;
        }

        public async Task<string> GetCodeItemByItemIDAsync(int ItemID)
        {
            return await _ItemRepository.GetCodeItemByItemIDAsync(ItemID);
        }

        public async Task<bool> SaveItemAsync(clsItemsEntities ItemEntities)
        {
            switch (ItemEntities.Mode)
            {
                case enMode.AddNew:
                   
                    if (await _ItemRepository.AddAsync(ItemEntities))
                    {
                        if (ItemEntities.ItemType == enItemType.Lost)
                        {
                            clsClaim_BLL Claim = new clsClaim_BLL();

                            clsClaimsEntities claimsEntities = new clsClaimsEntities();
                            claimsEntities.ClaimerDetails = ItemEntities.GeneralDescription;
                            claimsEntities.OwnerUserID = (int)ItemEntities.UserID;
                            claimsEntities.ItemID = (int)ItemEntities.ItemID;

                            if ( !await Claim.AddClaimAsync(claimsEntities)) { return false; }
                        }


                        ItemEntities.Mode = enMode.Update;
                        return true;
                    }
                    break;

                case enMode.Update:
                    return await _ItemRepository.UpdateAsync(ItemEntities);
            }

            return false;
        }

    }
}
