using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DataAccess_WLRS.Interface
{
    public interface IGenericRepository<T> where T : class
    {
       Task<DataTable> GetAllAsync();

        Task<T> FindAsync(int ID);
        Task<bool> IsExistAsync(int ID);

        Task<bool> AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int ID);

    }
}
