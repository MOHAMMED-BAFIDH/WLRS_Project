using DataAccess_WLRS;
using DataAccess_WLRS.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WLRS_Project;
using Entities_WLRS;
using DataAccess_WLRS.Repositories;

namespace Business_WLRS
{
    public class clsUsers_BLL
    {

        private readonly IUsersRepository _UsersRepository;
        private readonly ILocationRepository _LocationRepository;
        private readonly ITrustedHubs _TrustedHubs;

        public clsUsers_BLL()
        {
            _UsersRepository = new ClsUsers_DAL();
            _LocationRepository = new clsLocation_DAL();
            _TrustedHubs = new clsTrustedHubs_DAL();
        }

        public clsUsers_BLL(IUsersRepository UsersRepository, ILocationRepository LocationRepository,ITrustedHubs TrustedHubs)
        {
            _UsersRepository = UsersRepository;
            _LocationRepository = LocationRepository;
            _TrustedHubs  =  TrustedHubs;
        }

        public DataTable GetAllUsers()
        {
           return _UsersRepository.GetAll();
        }

        public clsUsersEntities FindUser(int UserID)
        {
            clsUsersEntities User =  _UsersRepository.Find(UserID);
            User.LocationsEntities = _LocationRepository.Find((int)User.LocationID);

            return User;
        }

        public clsUsersEntities IsExistUserByEmailOrPhoneAndPassword(string EmailOrPhone,string Password)
        {
            string pass = clsValidation.ComputeHash(Password);

            if(!string.IsNullOrWhiteSpace( EmailOrPhone) && !string.IsNullOrWhiteSpace(pass))
            {
               if (clsValidation.CheckEmail(EmailOrPhone))
               {
                    return _UsersRepository.IsExistUserByEmailAndPassword(EmailOrPhone, pass);
               }
               else
               {
                    return _UsersRepository.IsExistUserByPhoneAndPassword(EmailOrPhone, pass);
               }
            }

            return null;
        }

        public bool IsExistUser(int UserID)
        {
            return _UsersRepository.IsExist(UserID);
        }

        public bool CheckEmailIsExist(string Email)
        {
            return _UsersRepository.CheckEmailIsExist(Email);
        }

        public bool CheckPhoneIsExist(string Phone)
        {
            return _UsersRepository.CheckPhoneIsExist(Phone);
        }

        public bool ChangePassword(int UserID, string Password)
        {
            Password = clsValidation.ComputeHash(Password);

            return _UsersRepository.ChangePassword(UserID, Password);
        }

        public bool SaveUser(clsUsersEntities UsersEntities)
        {
            
            switch (UsersEntities.Mode)
            {
                case enMode.AddNew:

                    UsersEntities.Password = clsValidation.ComputeHash(UsersEntities.Password);

                    if (_UsersRepository.Add(UsersEntities))
                    {
                        UsersEntities.Mode = enMode.Update;
                        return true;
                    }
                    break;

                    case enMode.Update:
                        return _UsersRepository.Update(UsersEntities);

            }

            return false;
        }


    }
}
