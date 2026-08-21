using DataAccess_WLRS.Interface;
using DataAccess_WLRS.Repositories;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_WLRS
{
    public class clsClaim_BLL
    {

        private readonly IClaimsRepository _ClaimsRepository;

        public clsClaim_BLL()
        {
            _ClaimsRepository = new clsClaim_DAL();
        }

        public clsClaim_BLL(IClaimsRepository claimsRepository)
        {
            _ClaimsRepository = claimsRepository;
        }

        public bool AddClaim(clsClaimsEntities ClaimsEntities)
        {
            return _ClaimsRepository.Add(ClaimsEntities);
        }
        public bool IsRequiredByItemID(int ItemID)
        {
            return _ClaimsRepository.IsRequiredByItemID(ItemID);
        }

        public int GetClaimIDByItemID(int ItemID)
        {
            return _ClaimsRepository.GetClaimIDByItemID(ItemID);
        }

    }
}
