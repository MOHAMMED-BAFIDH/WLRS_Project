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
        DataTable GetAll();

        T Find(int ID);
        bool IsExist(int ID);

        bool Add(T entity);
        bool Update(T entity);
        bool Delete(int ID);

    }
}
