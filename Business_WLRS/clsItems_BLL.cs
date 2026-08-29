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

        public DataTable GetItems(int PageNumber)
        {
            return _ItemRepository.GetAll(PageNumber);
        }
        public DataTable GetWaitingItems(int HubID)
        {
            return _ItemRepository.GetWaitingItems(HubID);
        }

        public DataTable GetDepositItems(int HubID)
        {
            return _ItemRepository.GetDepositItems(HubID);
        }

       public DataTable  InfoPickupandLost(int ItemID)
        {
            return _ItemRepository.InfoPickupandLost(ItemID);
        }
       
        public int GetTotalItems()
        {
            return _ItemRepository.GetTotalItems();
        }

        public clsItemsEntities FindItem(int itemID)
        {
            clsItemsEntities ItemsEntities = _ItemRepository.Find(itemID);

            ItemsEntities.FinderUsersEntities = _UsersRepository.Find((int)ItemsEntities.UserID);
            ItemsEntities.CategoriesEntities = _CategoriesRepository.Find((int)ItemsEntities.CategoryID);

            if (ItemsEntities.HubID != null)
                ItemsEntities.HubsEntities = _TrustedHubs.Find((int)ItemsEntities.HubID);

            ItemsEntities.LocationEntities = _LocationRepository.Find((int)ItemsEntities.LocationID);

            return ItemsEntities;
        }

        public string GetCodeItemByItemID(int ItemID)
        {
            return _ItemRepository.GetCodeItemByItemID(ItemID);
        }

        public bool SaveItem(clsItemsEntities ItemEntities)
        {
            switch (ItemEntities.Mode)
            {
                case enMode.AddNew:
                   
                    if (_ItemRepository.Add(ItemEntities))
                    {
                        if (ItemEntities.ItemType == enItemType.Lost)
                        {
                            clsClaim_BLL Claim = new clsClaim_BLL();

                            clsClaimsEntities claimsEntities = new clsClaimsEntities();
                            claimsEntities.ClaimerDetails = ItemEntities.GeneralDescription;
                            claimsEntities.OwnerUserID = (int)ItemEntities.UserID;
                            claimsEntities.ItemID = (int)ItemEntities.ItemID;

                            if (!Claim.AddClaim(claimsEntities)) { return false; }
                        }


                        ItemEntities.Mode = enMode.Update;
                        return true;
                    }
                    break;

                case enMode.Update:
                    return _ItemRepository.Update(ItemEntities);
            }

            return false;
        }

    }
}
