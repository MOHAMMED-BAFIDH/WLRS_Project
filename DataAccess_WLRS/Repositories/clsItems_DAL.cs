using DataAccess_WLRS.Interface;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Repositories
{
    public class clsItems_DAL : IItemsRepository
    {

       public async Task<DataTable> GetAllAsync(int PageNumber)
        {
            DataTable Items = new DataTable();

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetItems", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@PageNumber", PageNumber);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                Items.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Items;
        }

        public async Task<DataTable> GetWaitingItemsAsync(int HubID)
        {
            DataTable Items = new DataTable();

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetWaitingItems", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@HubID", HubID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                Items.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Items;
        }

       public async Task<DataTable> GetDepositItemsAsync(int HubID)
        {
            DataTable Items = new DataTable();

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_GetDepositItems", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@HubID", HubID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                Items.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Items;
        }

        public async Task<DataTable> InfoPickupandLostAsync(int ItemID)
        {
            DataTable Items = new DataTable();

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select CONCAT(' ',Finder.FirstName + ' ' + Finder.SecondName + ' ' + Finder.ThirdName + ' ' + Finder.LastName) as FullNamePickup,
                                 	   Finder.Phone,
                                 	   CONCAT(' ',Claimer.FirstName + ' ' + Claimer.SecondName + ' ' + Claimer.ThirdName + ' ' + Claimer.LastName) as FullNameLost
                                  from Claims C
                                 inner join Users Finder On Finder.UserID = C.FinderUserID
                                 
                                 left join Items I On C.ItemID = I.ItemID
                                 
                                 Left join Users Claimer On Claimer.UserID = C.OwnerUserID
                                 
                                 Where I.ItemID = @ItemID and I.Status in(2,3)";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ItemID", ItemID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                Items.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Items;
        }
        
        public async Task<clsItemsEntities> FindAsync(int ItemID)
        {
            clsItemsEntities ItemEntity = new clsItemsEntities();

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindItem", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ItemID", ItemID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                ItemEntity.ItemID = ItemID;

                                ItemEntity.ItemType = (enItemType)Reader["ItemType"];
                                ItemEntity.Title = Reader["Title"].ToString();
                                ItemEntity.GeneralDescription = Reader["Description"].ToString();
                                ItemEntity.IncidentDate = (DateTime)Reader["IncidentDate"];
                                ItemEntity.Status = (enItemStatus)Reader["Status"];
                                ItemEntity.CreatedAt = (DateTime)Reader["CreatedAt"];
                                ItemEntity.UserID = (int)Reader["UserID"];
                                ItemEntity.CategoryID = (int)Reader["CategoryID"];
                                ItemEntity.LocationID = (int)Reader["LocationID"];


                                if (Reader["HubID"] != null && Reader["HubID"] != DBNull.Value)
                                    ItemEntity.HubID = (int)Reader["HubID"];
                                else
                                    ItemEntity.HubID = null;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return ItemEntity;
        }
        public async Task<bool> IsExistAsync(int ID)
        {
            throw new NotImplementedException();
        }
       
        public async Task<bool> AddAsync(clsItemsEntities entity)
        {
            bool Saccessfully = false;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_InsertItem", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ItemType", (int)entity.ItemType);
                        Command.Parameters.AddWithValue("@Title", entity.Title);
                        Command.Parameters.AddWithValue("@GeneralDescription", entity.GeneralDescription);
                        Command.Parameters.AddWithValue("@IncidentDate", entity.IncidentDate);
                        Command.Parameters.AddWithValue("@UserID", entity.UserID);
                        Command.Parameters.AddWithValue("@CategoryID", entity.CategoryID);
                        Command.Parameters.AddWithValue("@LocationID", entity.LocationID);

                        SqlParameter OutputParam = new SqlParameter("@NewID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output

                        };
                        Command.Parameters.Add(OutputParam);

                        Connection.Open();

                        object Result = Command.ExecuteNonQuery();

                        if (Result != null && OutputParam.Value != DBNull.Value)
                        {
                            entity.ItemID = Convert.ToInt32(OutputParam.Value);

                            Saccessfully = true;
                        }

                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Saccessfully;
        }

        public async Task<bool> UpdateAsync(clsItemsEntities entity)
        {
            bool Saccessfully = false;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_UpdateItem", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ItemID", entity.ItemID);
                        Command.Parameters.AddWithValue("@ItemType", (int)entity.ItemType);
                        Command.Parameters.AddWithValue("@Title", entity.Title);
                        Command.Parameters.AddWithValue("@GeneralDescription", entity.GeneralDescription);

                        Connection.Open();

                        object Result = Command.ExecuteNonQuery();

                        if (Result != null && Result != DBNull.Value)
                        {
                            Saccessfully = true;
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Saccessfully;
        }

        public async Task<string> GetCodeItemByItemIDAsync(int ItemID)
        {
            string CodeNumber = string.Empty;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select ClaimCode from Claims Where ItemID = @ItemID and ClaimCode is not null";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ItemID", ItemID);

                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            CodeNumber = Result.ToString();
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return CodeNumber;
        }

        public async Task<bool> DeleteAsync(int ID)
        {
            throw new NotImplementedException();
        }

        public int GetTotalItems()
        {
            int TotalItems = 0;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select Count(*) as TotalItems from Items Where Status not In(3,4)";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                            Connection.Open();

                            object Result = Command.ExecuteScalar();

                            if (Result != null && Result != DBNull.Value)
                                TotalItems = int.Parse(Result.ToString());
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return TotalItems;
        }

        public async Task<DataTable> GetAllAsync()
        {
            throw new NotImplementedException();
        }
    }
}
