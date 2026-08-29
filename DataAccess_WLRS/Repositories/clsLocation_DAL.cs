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
    public class clsLocation_DAL : ILocationRepository
    {

        public DataTable GetAll()
        {
           throw new NotImplementedException();
        }

      public DataTable GetAllDistrict()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select District from Locations";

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

        public int? GetLocationIDByLocationName(string LocationName)
        {
            int? LocationID = null;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select LocationID from Locations
                                 Where District = @LocationName";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LocationName", LocationName);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            LocationID = int.Parse(Result.ToString());
                        else
                            LocationID = null;
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }

            }
            return LocationID;
        }

        public string GetLocationNameByLocationID(int LocationID)
        {
            string LocationName = "";

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select District from Locations
                                 Where  LocationID= @LocationID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@LocationID", LocationID);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            LocationName = Result.ToString();
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }
            }
            return LocationName;
        }

        public clsLocationEntities Find(int LocationID)
        {
            clsLocationEntities CategoryEntities = new clsLocationEntities();

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select * From Locations Where LocationID = @LocationID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {

                    Command.Parameters.AddWithValue("@LocationID", LocationID);

                    Connection.Open();

                    using (SqlDataReader Reader = Command.ExecuteReader())
                    {
                        if (Reader.Read())
                        {
                            CategoryEntities.LocationID = LocationID;
                            CategoryEntities.District = Reader["District"].ToString();
                        }
                        else
                            CategoryEntities = null;
                    }
                }
            }
            return CategoryEntities;
        }
       public bool IsExist(int ID)
        {
            return false;
        }

        public bool Add( clsLocationEntities entity)
        {
            return false;
        }
        public bool Update(clsLocationEntities entity)
        {
            return false;
        }
        public bool Delete(int ID)
        {
            return false;
        }

    }
}
