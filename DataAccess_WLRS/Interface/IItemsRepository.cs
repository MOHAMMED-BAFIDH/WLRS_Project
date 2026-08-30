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
        Task<DataTable> GetAllAsync(int PageNumber);
        Task<string> GetCodeItemByItemIDAsync(int ItemID);
        Task<DataTable> GetWaitingItemsAsync(int HubID);
        Task<DataTable> GetDepositItemsAsync(int HubID);
        Task<DataTable> InfoPickupandLostAsync(int ItemID);

        int GetTotalItems();

    }
}
