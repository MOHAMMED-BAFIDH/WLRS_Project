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

        public clsItems_BLL()
        {
            _ItemRepository = new clsItems_DAL();
        }

        public clsItems_BLL(IItemsRepository ItemsRepository)
        {
            _ItemRepository = ItemsRepository;
        }

        public DataTable GetItems(int PageNumber)
        {
            return _ItemRepository.GetAll(PageNumber);
        }

        public int GetTotalItems()
        {
            return _ItemRepository.GetTotalItems();
        }

        public clsItemsEntities FindItem(int itemID)
        {
            return _ItemRepository.Find(itemID);
        }

        public bool SaveItem(clsItemsEntities ItemEntities)
        {

            switch (ItemEntities.Mode)
            {
                case enMode.AddNew:

                    if (_ItemRepository.Add(ItemEntities))
                    {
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
