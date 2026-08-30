using DataAccess_WLRS.Interface;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DataAccess_WLRS
{
    public class ClsUsers_DAL : IUsersRepository
    {       
       public async Task< DataTable> GetAllAsync()
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select * from Users";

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

       public async Task<clsUsersEntities> FindAsync(int UserID)
        {
            clsUsersEntities UserEntity = new clsUsersEntities();


            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindUser", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@UserID", UserID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                UserEntity.UserID = UserID;

                                UserEntity.FirstName = Reader["FirstName"].ToString();
                                UserEntity.SecondName = Reader["SecondName"].ToString();
                                UserEntity.ThirdName = Reader["ThirdName"].ToString();
                                UserEntity.LastName = Reader["LastName"].ToString();
                                UserEntity.Phone = Reader["Phone"].ToString();
                                UserEntity.AreaName = Reader["AreaName"].ToString();
                                UserEntity.Password = Reader["Password"].ToString();
                                UserEntity.CreatedAt = DateTime.Parse(Reader["CreatedAt"].ToString());
                                UserEntity.LocationID = int.Parse(Reader["LocationID"].ToString());

                                if (Reader["Email"] != null && Reader["Email"] != DBNull.Value)
                                    UserEntity.Email = Reader["Email"].ToString();
                                else
                                    UserEntity.Email = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                //Console.WriteLine(' ');
            }
            return UserEntity;
        }

       public clsUsersEntities IsExistUserByEmailAndPassword(string Email, string Password)
        {
            clsUsersEntities entity = new clsUsersEntities();

            try
            {

                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select * from Users
                                 Where Email = @Email and Password = @Password";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@Email", Email);
                        Command.Parameters.AddWithValue("@Password", Password);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                entity.UserID = (int)Reader["UserID"];

                                entity.FirstName = Reader["FirstName"].ToString();
                                entity.SecondName = Reader["SecondName"].ToString();
                                entity.ThirdName = Reader["ThirdName"].ToString();
                                entity.LastName = Reader["LastName"].ToString();
                                entity.Phone = Reader["Phone"].ToString();
                                entity.AreaName = Reader["AreaName"].ToString();
                                entity.UserRole = (int)Reader["UserRole"];
                                entity.Password = Reader["Password"].ToString();
                                entity.CreatedAt = (DateTime)Reader["CreatedAt"];
                                entity.LocationID = (int)Reader["LocationID"];


                                if (Reader["Email"] != null && Reader["Email"] != DBNull.Value)
                                    entity.Email = Reader["Email"].ToString();
                                else
                                    entity.Email = null;

                                if (Reader["HubID"] != null && Reader["HubID"] != DBNull.Value)
                                    entity.HubID = (int)Reader["HubID"];
                                else
                                    entity.HubID = null;
                            }
                        }


                    }

                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return entity;
        }

        public clsUsersEntities IsExistUserByPhoneAndPassword(string Phone, string Password)
        {
            clsUsersEntities entity = new clsUsersEntities();

            try
            {

                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select * from Users
                                 Where Phone  = @Phone and Password = @Password";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {

                        Command.Parameters.AddWithValue("@Phone", Phone);
                        Command.Parameters.AddWithValue("@Password", Password);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                entity.UserID = (int)Reader["UserID"];

                                entity.FirstName = Reader["FirstName"].ToString();
                                entity.SecondName = Reader["SecondName"].ToString();
                                entity.ThirdName = Reader["ThirdName"].ToString();
                                entity.LastName = Reader["LastName"].ToString();
                                entity.Phone = Reader["Phone"].ToString();
                                entity.AreaName = Reader["AreaName"].ToString();
                                entity.UserRole = (int)Reader["UserRole"];
                                entity.Password = Reader["Password"].ToString();
                                entity.CreatedAt = (DateTime)Reader["CreatedAt"];
                                entity.LocationID = (int)Reader["LocationID"];

                                if (Reader["Email"] != null && Reader["Email"] != DBNull.Value)
                                    entity.Email = Reader["Email"].ToString();
                                else
                                    entity.Email = null;

                                if (Reader["HubID"] != null && Reader["HubID"] != DBNull.Value)
                                    entity.HubID = (int)Reader["HubID"];
                                else
                                    entity.HubID = null;
                            }
                        }
                    }

                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return entity;
        }

        public async Task<bool> IsExistAsync(int ID)
        {
            throw new NotImplementedException();
        }

        public bool CheckEmailIsExist(string Email)
        {
            bool IsExsist = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select 1 from Users
                                 Where Email = @Email";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {

                        Command.Parameters.AddWithValue("@Email", Email);


                        Connection.Open();

                        object result = Command.ExecuteScalar();

                        if (result != null)
                        {
                            IsExsist = true;
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return IsExsist;
        }

        public bool CheckPhoneIsExist(string Phone)
        {
            bool IsExsist = false;

            try
            {

                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select 1 from Users
                                 Where Phone = @Phone";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {

                        Command.Parameters.AddWithValue("@Phone", Phone);

                        Connection.Open();

                        object result = Command.ExecuteScalar();

                        if (result != null)
                        {
                            IsExsist = true;
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return IsExsist;
        }

       public async Task<bool> AddAsync(clsUsersEntities entity)
        {
            bool Saccessfully = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_InsertUser", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@FirstName", entity.FirstName);
                        Command.Parameters.AddWithValue("@SecondName", entity.SecondName);
                        Command.Parameters.AddWithValue("@ThirdName", entity.ThirdName);
                        Command.Parameters.AddWithValue("@LastName", entity.FirstName);
                        Command.Parameters.AddWithValue("@Phone", entity.Phone);
                        Command.Parameters.AddWithValue("@AreaName", entity.AreaName);
                        Command.Parameters.AddWithValue("@Password", entity.Password);
                        Command.Parameters.AddWithValue("@LocationID", entity.LocationID);

                        if (entity.Email != null && entity.Email != "")
                            Command.Parameters.AddWithValue("@Email", entity.Email);
                        else
                            Command.Parameters.AddWithValue("@Email", DBNull.Value);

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

        public async Task<bool> UpdateAsync(clsUsersEntities entity)
        {
            bool Saccessfully = false;

            try
            {

                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_UpdateUser", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@UserID", entity.UserID);
                        Command.Parameters.AddWithValue("@FirstName", entity.FirstName);
                        Command.Parameters.AddWithValue("@SecondName", entity.SecondName);
                        Command.Parameters.AddWithValue("@ThirdName", entity.ThirdName);
                        Command.Parameters.AddWithValue("@LastName", entity.LastName);
                        Command.Parameters.AddWithValue("@Phone", entity.Phone);
                        Command.Parameters.AddWithValue("@AreaName", entity.AreaName);
                        Command.Parameters.AddWithValue("@Password", entity.Password);

                        if (entity.Email != null && entity.Email != "")
                            Command.Parameters.AddWithValue("@Email", entity.Email);
                        else
                            Command.Parameters.AddWithValue("@Email", DBNull.Value);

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

       public async Task<bool> DeleteAsync(int ID)
        { throw new NotImplementedException(); }

       public bool ChangePassword(int UserID, string Password)
        {
            bool Saccessfully = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Update Users
                                 Set Password = @Password
                                 Where UserID = @UserID";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {

                        Command.Parameters.AddWithValue("@UserID", UserID);
                        Command.Parameters.AddWithValue("@Password", Password);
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

    }
}
