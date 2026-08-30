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
    public class clsClaim_DAL : IClaimsRepository
    {
        async Task<bool> IGenericRepository<clsClaimsEntities>.AddAsync(clsClaimsEntities entity)
        {
            bool Saccessfully = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_InsertClaim", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ClaimerDetails", entity.ClaimerDetails);
                        Command.Parameters.AddWithValue("@OwnerUserID", entity.OwnerUserID);
                        Command.Parameters.AddWithValue("@ItemID", entity.ItemID);

                        if (entity.FinderUserID != null && entity.FinderUserID > 0)
                        {
                            Command.Parameters.AddWithValue("@FinderUserID", entity.FinderUserID);
                        }
                        else
                            Command.Parameters.AddWithValue("@FinderUserID", DBNull.Value);

                        SqlParameter OutputParam = new SqlParameter("@NewID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(OutputParam);

                        Connection.Open();

                        object Result = Command.ExecuteNonQuery();

                        if (Result != null && Result != DBNull.Value)
                        {
                            entity.ClaimID = Convert.ToInt32(OutputParam.Value);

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

        async Task<bool> IGenericRepository<clsClaimsEntities>.DeleteAsync(int ID)
        {
            throw new NotImplementedException();
        }

        async Task<clsClaimsEntities> IGenericRepository<clsClaimsEntities>.FindAsync(int ClaimID)
        {
            clsClaimsEntities ClaimEntities = new clsClaimsEntities();

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {

                    string Query = @"Select * from Claims Where ClaimID = @ClaimID";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {

                        Command.Parameters.AddWithValue("@ClaimID", ClaimID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                ClaimEntities.ClaimID = ClaimID;
                                ClaimEntities.ClaimerDetails = Reader["ClaimerDetails"].ToString();
                                ClaimEntities.ClaimCode = Reader["ClaimCode"].ToString();
                                ClaimEntities.Date = (DateTime)Reader["Date"];
                                ClaimEntities.Status = (enClaimStatus)Reader["Status"];
                                ClaimEntities.OwnerUserID = (int)Reader["OwnerUserID"];
                                ClaimEntities.ItemID = (int)Reader["ItemID"];

                                if (Reader["FinderUserID"] != DBNull.Value)
                                    ClaimEntities.FinderUserID = (int)Reader["FinderUserID"];
                                else
                                    ClaimEntities.FinderUserID = null;


                            }
                            else
                                ClaimEntities = null;
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return ClaimEntities;
        }

        async Task<bool> IClaimsRepository.DeliveryOfTheLostAsync(clsClaimsEntities entity, int HubID)
        {
            bool Saccessfully = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_ConfirmClaim", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ClaimID", entity.ClaimID);
                        Command.Parameters.AddWithValue("@ItemID", entity.ItemID);
                        Command.Parameters.AddWithValue("@FinderUserID", entity.FinderUserID);
                        Command.Parameters.AddWithValue("@HubID", HubID);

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

        public async Task<bool> DeliveryConfirmationAsync(int ItemID)
        {
            bool Saccessfully = false;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeliveryConfirmation", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ItemID", ItemID);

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

        public async Task<bool> DeliveryDoneAsync(int ClaimID)
        {
            bool Saccessfully = false;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Update Items 
                                 Set Status = 4
                                 Where ItemID  = (
                                 Select ItemID from Claims Where ClaimID = @ClaimID)";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {

                        Command.Parameters.AddWithValue("@ClaimID", ClaimID);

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

        public bool RequestRefusal(int ClaimID)
        {
            bool Saccessfully = false;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {

                    string Query = @"Update Claims
                                 set Status = 3
                                 where ClaimID = @ClaimID";


                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ClaimID", ClaimID);

                        Connection.Open();

                        object Result = Command.ExecuteNonQuery();

                        if (Result != null && Result != DBNull.Value)
                            Saccessfully = true;
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Saccessfully;
        }

        public string SendGmail(int ItemID)
        {
            string Gmail = string.Empty;

            using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
            {
                string Query = @"Select U.Email from Claims C
                                 inner join Users U  on U.UserID = C.UserID
                                 Where c.ItemID = @ItemID";

                using (SqlCommand Command = new SqlCommand(Query, Connection))
                {
                    Command.Parameters.AddWithValue("@ItemID", ItemID);

                    try
                    {
                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            Gmail = Result.ToString();
                    }
                    catch (Exception)
                    {
                        //Console.WriteLine("Error: " + Ex.Message);
                    }
                }
            }

            return Gmail;
        }

        async Task<DataTable> IGenericRepository<clsClaimsEntities>.GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<DataTable> GetAllClaimsByUserIDAsync(int UserID)
        {

            DataTable Claims = new DataTable();

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {

                    using (SqlCommand Command = new SqlCommand("SP_GetAllClaimsByUserID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@UserID", UserID);

                        Connection.Open();

                        using (SqlDataReader Reader = Command.ExecuteReader())
                        {
                            if (Reader.HasRows)
                            {
                                Claims.Load(Reader);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Claims;
        }

        async Task<bool> IGenericRepository<clsClaimsEntities>.IsExistAsync(int ClaimID)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsExistUserInClaimAsync(int OwnerUserID)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {

                    string Query = @"Select Found = 1 from Claims Where OwnerUserID = @OwnerUserID and Status != 3";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@OwnerUserID", OwnerUserID);

                            Connection.Open();

                            object Result = Command.ExecuteScalar();

                            if (Result != null && Result != DBNull.Value)
                                IsFound = true;
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return IsFound;
        }

        async Task<bool> IGenericRepository<clsClaimsEntities>.UpdateAsync(clsClaimsEntities entity)
        {
            throw new NotImplementedException();
        }

        public bool IsAccptableByItemID(int ItemID, int OwnerUserID)
        {
            bool IsFound = false;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {

                    string Query = @"Select Found = 1 from Claims Where ItemID = @ItemID and OwnerUserID = @OwnerUserID and Status =  2";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ItemID", ItemID);
                        Command.Parameters.AddWithValue("@OwnerUserID", OwnerUserID);
                            Connection.Open();

                            object Result = Command.ExecuteScalar();

                            if (Result != null && Result != DBNull.Value)
                                IsFound = true;
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return IsFound;
        }

        public bool OnDeliveryByItemID(int ItemID, int OwnerUserID)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {

                    string Query = @"Select Found = 1 from Claims Where ItemID = @ItemID and OwnerUserID = @OwnerUserID and Status =  1";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ItemID", ItemID);
                        Command.Parameters.AddWithValue("@OwnerUserID", OwnerUserID);

                        Connection.Open();

                        object Result = Command.ExecuteScalar();

                        if (Result != null && Result != DBNull.Value)
                            IsFound = true;
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return IsFound;
        }

        async Task<bool> IClaimsRepository.IsRequiredByItemIDandOwnerUserIDAsync(int ItemID,int OwnerUserID)
        {
            bool IsFound = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {

                    string Query = @"Select Found = 1 from Claims Where ItemID = @ItemID and OwnerUserID = @OwnerUserID and Status =  3";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ItemID", ItemID);
                        Command.Parameters.AddWithValue("@OwnerUserID", OwnerUserID);

                            Connection.Open();

                            object Result = Command.ExecuteScalar();

                            if (Result != null && Result != DBNull.Value)
                                IsFound = true;
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return IsFound;
        }

        async Task<int> IClaimsRepository.GetClaimIDByItemIDAsync(int ItemID)
        {
            int? ClaimID = null;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select ClaimID from Claims Where ItemID = @ItemID and Status != 3";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ItemID", ItemID);

                            Connection.Open();

                            object Result = Command.ExecuteScalar();

                            if (Result != null && Result != DBNull.Value)
                                ClaimID = (int)Result;
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return (int)ClaimID;
        }

       public async Task<enClaimStatus> GetStatusClaimItemAsync(int ItemID)
        {
            enClaimStatus Status = enClaimStatus.None;

            try
            {


                using (SqlConnection Connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString))
                {
                    string Query = @"Select Top 1 Status from Claims Where ItemID = @ItemID
                                 Order By Date Desc ";

                    using (SqlCommand Command = new SqlCommand(Query, Connection))
                    {
                        Command.Parameters.AddWithValue("@ItemID", ItemID);

                            Connection.Open();

                            object Result = Command.ExecuteScalar();

                            if (Result != null && Result != DBNull.Value)
                                Status = (enClaimStatus)Result;
                    }
                }
            }
            catch (Exception)
            {
                //Console.WriteLine("Error: " + Ex.Message);
            }
            return Status;
        }


    }
}
