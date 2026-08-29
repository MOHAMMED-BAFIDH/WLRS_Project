using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Interface
{
    public interface IItemsRepository : IGenericRepository<clsItemsEntities>
    {

        DataTable GetAll(int PageNumber);
        string GetCodeItemByItemID(int ItemID);
        DataTable GetWaitingItems(int HubID);
        DataTable GetDepositItems(int HubID);

        DataTable InfoPickupandLost(int ItemID);

        int GetTotalItems();

    }
}
