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
    public class clsClaim_DAL : IClaimsRepository
    {

 

        bool IGenericRepository<clsClaimsEntities>.Add(clsClaimsEntities entity)
        {
            bool Saccessfully = false;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_InsertClaim", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PurposeDetails", entity.ClaimerDetails);
                    Command.Parameters.AddWithValue("@UserID", entity.UserID);
                    Command.Parameters.AddWithValue("@ItemID", entity.ItemID);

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

        bool IGenericRepository<clsClaimsEntities>.Delete(int ID)
        {
            throw new NotImplementedException();
        }

        clsClaimsEntities IGenericRepository<clsClaimsEntities>.Find(int ID)
        {
            throw new NotImplementedException();
        }

        DataTable IGenericRepository<clsClaimsEntities>.GetAll()
        {
            throw new NotImplementedException();
        }

        bool IGenericRepository<clsClaimsEntities>.IsExist(int ID)
        {
            throw new NotImplementedException();
        }

        bool IGenericRepository<clsClaimsEntities>.Update(clsClaimsEntities entity)
        {
            throw new NotImplementedException();
        }

        bool IClaimsRepository.IsRequiredByItemID(int ItemID)
        {
            bool IsFound = false;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select Found = 1 from Claims Where ItemID = @ItemID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ItemID", ItemID);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            IsFound = true;
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }
            }

            return IsFound;
        }

        int IClaimsRepository.GetClaimIDByItemID(int ItemID)
        {
            int? ClaimID = null;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select Found = 1 from Claims Where ItemID = @ItemID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ItemID", ItemID);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            ClaimID = (int)Result;
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }
            }

            return int.Parse(ClaimID.ToString());
        }

    }
}
