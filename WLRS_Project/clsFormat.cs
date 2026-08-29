using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WLRS_Project
{
    public class clsFormat
    {
        public static string DateFormat(DateTime date)
        {
            return date.ToString("dd/MM/yyy");
        }
    }
}
