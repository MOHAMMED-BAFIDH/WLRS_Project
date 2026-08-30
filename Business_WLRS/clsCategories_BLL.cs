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

        public Task<DataTable> GatAllCategoryNameAsync()
        {
           return  _CategoryRepository.GetAllAsync();
        }

        public async Task<clsCategoriesEntities> FindCategoryAsync(int CategoryID)
        {
            return await _CategoryRepository.FindAsync(CategoryID);
        }

        public async Task<int?> GetCategoryIDByCategoryNameAsync(string CategoryName)
        {
            return await _CategoryRepository.GetCategoryIDByCategoryNameAsync(CategoryName);
        }

        public async Task<string> GetCategoryNameByCategoryIDAsync(int CategoryID)
        {
            return await _CategoryRepository.GetCategoryNameByCategoryIDAsync(CategoryID);
        }

    }
}
