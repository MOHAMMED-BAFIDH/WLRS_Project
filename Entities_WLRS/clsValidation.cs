using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace WLRS_Project
{
    public class clsValidation
    {
        public static bool CheckEmail(string Email)
        {
            int Size = Email.Length - 10;

            if (Size < 0) { return false; }

            string Result = Email.Remove(0, Size);
            if (Result == "@gmail.com")
                return true;

            return false;
        }

        public static bool ValidateEmail(string Email)
        {
            if (!CheckEmail(Email)) { return false;}

            if (string.IsNullOrWhiteSpace(Email)) { return false; };

            string pattern = "^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\\.[a-zA-Z0-9-]+)*$";

            Regex regex = new Regex(pattern);

            return regex.IsMatch(Email);
        }

        public static string ComputeHash(string Password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Password));

                return BitConverter.ToString(hashBytes).Replace("-", "");
            }
        }
    }
}
