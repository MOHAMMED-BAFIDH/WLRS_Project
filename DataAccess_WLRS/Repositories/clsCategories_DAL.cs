using DataAccess_WLRS.Interface;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Repositories
{
    public class clsCategories_DAL : ICategoriesRepository
    {
        public async Task<bool> AddAsync(clsCategoriesEntities entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(int ID)
        {
            throw new NotImplementedException();
        }

        public async Task<clsCategoriesEntities> FindAsync(int CategoryID)
        {
            clsCategoriesEntities CategoryEntities = new clsCategoriesEntities();

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {

                    string Query = @"Select * From Categories Where CategoryID = @CategoryID";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {

                        Command.Parameters.AddWithValue("@CategoryID", CategoryID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                CategoryEntities.CategoryID = CategoryID;
                                CategoryEntities.CategoryName = Reader["CategoryName"].ToString();
                                CategoryEntities.Description = Reader["Description"].ToString();
                            }
                            else
                                CategoryEntities = null;
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return CategoryEntities;
        }

        public async Task<DataTable> GetAllAsync()
        {
            DataTable dataTable = new DataTable();

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select CategoryName from Categories";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                            Connection.Open();
                            using (SqlDataReader reader = Command.ExecuteReader())
                            {
                                if (reader.HasRows)
                                {
                                    dataTable.Load(reader);
                                }
                            }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return dataTable;
        }

        public async Task<int?> GetCategoryIDByCategoryNameAsync(string CategoryName)
        {
            int? CategoryID = null;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select CategoryID from Categories
                                 Where  CategoryName= @CategoryName";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@CategoryName", CategoryName);

                            Connection.Open();

                            object Result = Command.ExecuteScalar();

                            if (Result != null && Result != DBNull.Value)
                                CategoryID = int.Parse(Result.ToString());
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return CategoryID;
        }

        public async Task<string> GetCategoryNameByCategoryIDAsync(int CategoryID )
        {
            string CategoryName = string.Empty;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select CategoryName from Categories
                                 Where  CategoryID= @CategoryID";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@CategoryID", CategoryID);

                            Connection.Open();

                            object Result = Command.ExecuteScalar();

                            if (Result != null && Result != DBNull.Value)
                                CategoryName = Result.ToString();
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return CategoryName;
        }

        public async Task<bool> IsExistAsync(int ID)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(clsCategoriesEntities entity)
        {
            throw new NotImplementedException();
        }
    }
}
