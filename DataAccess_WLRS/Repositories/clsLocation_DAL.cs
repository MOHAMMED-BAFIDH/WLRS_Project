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

        public async Task<DataTable> GetAllAsync()
        {
           throw new NotImplementedException();
        }

      public async Task<DataTable> GetAllDistrictAsync()
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select District from Locations";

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

        public async Task<int?> GetLocationIDByLocationNameAsync(string LocationName)
        {
            int? LocationID = null;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select LocationID from Locations
                                 Where District = @LocationName";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@LocationName", LocationName);

                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            LocationID = int.Parse(Result.ToString());
                        else
                            LocationID = null;
                    }

                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return LocationID;
        }

        public async Task<string> GetLocationNameByLocationIDAsync(int LocationID)
        {
            string LocationName = "";

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select District from Locations
                                 Where  LocationID= @LocationID";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@LocationID", LocationID);

                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            LocationName = Result.ToString();
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return LocationName;
        }

        public async Task<clsLocationEntities> FindAsync(int LocationID)
        {
            clsLocationEntities CategoryEntities = new clsLocationEntities();

            try
            {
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
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return CategoryEntities;
        }
       public async Task<bool> IsExistAsync(int ID)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> AddAsync( clsLocationEntities entity)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> UpdateAsync(clsLocationEntities entity)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> DeleteAsync(int ID)
        {
            throw new NotImplementedException();
        }

    }
}
