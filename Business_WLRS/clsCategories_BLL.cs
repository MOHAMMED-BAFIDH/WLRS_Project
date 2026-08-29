using DataAccess_WLRS.Interface;
using DataAccess_WLRS.Repositories;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_WLRS
{
    public class clsCategories_BLL
    {

        private readonly ICategoriesRepository _CategoryRepository;


        public clsCategories_BLL()
        {
            _CategoryRepository = new clsCategories_DAL();
        }

        public clsCategories_BLL(ICategoriesRepository categoriesRepository)
        {
            _CategoryRepository = categoriesRepository;
        }

        public DataTable GatAllCategoryName()
        {
           return  _CategoryRepository.GetAll();
        }

        public clsCategoriesEntities FindCategory(int CategoryID)
        {
            return _CategoryRepository.Find(CategoryID);
        }

        public int? GetCategoryIDByCategoryName(string CategoryName)
        {
            return _CategoryRepository.GetCategoryIDByCategoryName(CategoryName);
        }

        public string GetCategoryNameByCategoryID(int CategoryID)
        {
            return _CategoryRepository.GetCategoryNameByCategoryID(CategoryID);
        }

    }
}
