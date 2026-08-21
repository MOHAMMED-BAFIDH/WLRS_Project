using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Interface
{

    public interface ICategoriesRepository : IGenericRepository<clsCategoriesEntities>
    {
        int? GetCategoryIDByCategoryName(string CategoryName);
        string GetCategoryNameByCategoryID(int CategoryID);
    }

}
