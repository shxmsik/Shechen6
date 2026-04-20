using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Shechen6
{
    class SHA256Builder
    {
        public static string ConvertToHash(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            using (SHA256 sHA256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(text);
                byte[] hash = sHA256.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();

                foreach (byte h in hash)
                {
                    sb.Append(h.ToString("x2")); 
                }

                return sb.ToString();
            }
        }
    }
}