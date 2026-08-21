using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_WLRS.Interface
{
    public interface IClaimsRepository : IGenericRepository<clsClaimsEntities>
    {

        bool IsRequiredByItemID(int ItemID);
        int GetClaimIDByItemID(int ItemID);

    }
}
