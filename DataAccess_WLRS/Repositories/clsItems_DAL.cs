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

       public DataTable GetAll(int PageNumber)
        {
            DataTable Items = new DataTable();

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

            return Items;
        }

        public clsItemsEntities Find(int ItemID)
        {
            clsItemsEntities ItemEntity = new clsItemsEntities();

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

                            ItemEntity.ItemType = (int)Reader["ItemType"];
                            ItemEntity.Title = Reader["Title"].ToString();
                            ItemEntity.GeneralDescription = Reader["Description"].ToString();
                            ItemEntity.IncidentDate = (DateTime)Reader["IncidentDate"];
                            ItemEntity.Status = (int)Reader["Status"];
                            ItemEntity.CreatedAt = (DateTime)Reader["CreatedAt"];
                            ItemEntity.UserID = (int)Reader["UserID"];
                            ItemEntity.CategoryID = (int)Reader["CategoryID"];
                            ItemEntity.LocationID = int.Parse(Reader["LocationID"].ToString());

                            if (Reader["ImagePath"] != null && Reader["ImagePath"] != DBNull.Value)
                                ItemEntity.ImagePath = Reader["ImagePath"].ToString();
                            else
                                ItemEntity.ImagePath = null;

                            if (Reader["HubID"] != null && Reader["HubID"] != DBNull.Value)
                                ItemEntity.HubID = (int)Reader["HubID"];
                            else
                                ItemEntity.HubID = null;
                        }
                    }
                }
            }

            return ItemEntity;
        }
        public bool IsExist(int ID)
        {
            throw new NotImplementedException();
        }

        public bool Add(clsItemsEntities entity)
        {
            bool Saccessfully = false;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_InsertItem", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ItemType", entity.ItemType);
                    Command.Parameters.AddWithValue("@Title", entity.Title);
                    Command.Parameters.AddWithValue("@GeneralDescription", entity.GeneralDescription);
                    Command.Parameters.AddWithValue("@IncidentDate", entity.IncidentDate);
                    Command.Parameters.AddWithValue("@UserID", entity.UserID);
                    Command.Parameters.AddWithValue("@CategoryID", entity.CategoryID);
                    Command.Parameters.AddWithValue("@LocationID", entity.LocationID);

                    if (entity.ImagePath != null && entity.ImagePath != "")
                        Command.Parameters.AddWithValue("@ImagePath", entity.ImagePath);
                    else
                        Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                    Connection.Open();

                    object Result = Command.ExecuteNonQuery();

                    if (Result != null && Result != DBNull.Value)
                    {
                        Saccessfully = true;
                    }
                }
            }
            return Saccessfully;
        }

        public  bool Update(clsItemsEntities entity)
        {
            bool Saccessfully = false;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateItem", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ItemID", entity.ItemID);
                    Command.Parameters.AddWithValue("@Title", entity.Title);
                    Command.Parameters.AddWithValue("@GeneralDescription", entity.GeneralDescription);

                    if (entity.ImagePath != null && entity.ImagePath != "")
                        Command.Parameters.AddWithValue("@ImagePath", entity.ImagePath);
                    else
                        Command.Parameters.AddWithValue("@ImagePath", DBNull.Value);

                    Connection.Open();

                    object Result = Command.ExecuteNonQuery();

                    if (Result != null && Result != DBNull.Value)
                    {
                        Saccessfully = true;
                    }
                }
            }

            return Saccessfully;
        }


       public bool Delete(int ID)
        {
            throw new NotImplementedException();
        }

        public int GetTotalItems()
        {
            int TotalItems = 0;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select Count(*) as TotalItems from Items";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            TotalItems = int.Parse(Result.ToString());
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }
            }
            return TotalItems;
        }

        public DataTable GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
