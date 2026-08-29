using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Interface
{
    public interface IUsersRepository : IGenericRepository<clsUsersEntities>
    {
        clsUsersEntities IsExistUserByEmailAndPassword(string Email, string Password);
        clsUsersEntities IsExistUserByPhoneAndPassword(string Phone, string Password);

        bool CheckEmailIsExist(string Email);
        bool CheckPhoneIsExist(string Phone);

        bool ChangePassword(int UserID,string Password);

    }
}
