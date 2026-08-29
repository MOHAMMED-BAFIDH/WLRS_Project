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
    public class clsTrustedHubs_DAL : ITrustedHubs
    {
        public DataTable GetAllHubsName()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select HubName from TrustedHubs Order By HubID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    try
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
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }
            }
            return dataTable;
        }

       public int GetHubIDByHubName(string hubName)
        {
            int? HubID = null;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select HubID from TrustedHubs
                                 Where HubName = @hubName";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@hubName", hubName);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            HubID = (int)Result;
                        else
                            HubID = null;
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }

            }
            return (int)HubID;
        }

        public string GetHubNameByHubID(int HubID)
        {
            string HubName = null;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select HubName from TrustedHubs
                                 Where HubID  = @HubID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@HubID", HubID);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            HubName = Result.ToString();
                        else
                            HubName = null;
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }

            }
            return HubName;
        }

       public string  GetAddressByHubName(string hubName)
        {
            string Address = null;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select AddressDetails from TrustedHubs
                                 Where HubName  = @hubName";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@hubName", hubName);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            Address = Result.ToString();
                        else
                            Address = null;
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }

            }
            return Address;
        }

        public string GetContactNumberByHubName(string hubName)
        {
            string ContactNumber = null;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select ContactNumber from TrustedHubs
                                 Where HubName  = @hubName";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@hubName", hubName);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            ContactNumber = Result.ToString();
                        else
                            ContactNumber = null;
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }

            }
            return ContactNumber;
        }

        public bool Add( clsTrustedHubsEntities entity)
        {
            bool Saccessfully = false;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {

                using (SqlCommand Command = new SqlCommand("SP_InsertTrustedHub", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@HubName", entity.HubName);
                    Command.Parameters.AddWithValue("@AddressDetails", entity.AddressDetails);
                    Command.Parameters.AddWithValue("@ContactNumber", entity.ContactNumber);

                    SqlParameter OutputParam = new SqlParameter("@NewID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output

                    };
                    Command.Parameters.Add(OutputParam);

                    Connection.Open();

                    object Result = Command.ExecuteNonQuery();

                    if (Result != null && OutputParam.Value != DBNull.Value)
                    {
                        entity.HubID = Convert.ToInt32(OutputParam.Value);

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

        public clsTrustedHubsEntities Find(int HubID)
        {
            clsTrustedHubsEntities HubsEntities = new clsTrustedHubsEntities();

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {

                string Query = @"Select * From TrustedHubs Where HubID = @HubID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {

                    Command.Parameters.AddWithValue("@HubID", HubID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            HubsEntities.HubID = HubID;
                            HubsEntities.HubName = Reader["HubName"].ToString();
                            HubsEntities.AddressDetails = Reader["AddressDetails"].ToString();
                            HubsEntities.ContactNumber = Reader["ContactNumber"].ToString();
                        }
                        else
                            HubsEntities = null;
                    }
                }
            }
            return HubsEntities;
        }

        public DataTable GetAll()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select * from TrustedHubs Order By HubID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    try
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
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }
            }
            return dataTable;
        }

        public bool IsExist(int ID)
        {
            throw new NotImplementedException();
        }

        public bool Update(clsTrustedHubsEntities entity)
        {

            bool Saccessfully = false;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Update TrustedHubs
                           Set	HubName = @HubName,
                           		AddressDetails = @AddressDetails,
                           		ContactNumber = @ContactNumber
                           		Where HubID = @HubID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {

                    Command.Parameters.AddWithValue("@HubID", entity.HubID);
                    Command.Parameters.AddWithValue("@HubName", entity.HubName);
                    Command.Parameters.AddWithValue("@AddressDetails", entity.AddressDetails);
                    Command.Parameters.AddWithValue("@ContactNumber", entity.ContactNumber);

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
       
    }
}
