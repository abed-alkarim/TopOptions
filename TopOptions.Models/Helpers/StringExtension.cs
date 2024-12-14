using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Helpers
{
    public static class StringExtension
    {
        public static string FormatTemplate(this string template, params string[] date)
            => string.Format(template, date ?? new string[] { null });

        public static string JoinValues(this Microsoft.Extensions.Primitives.StringValues values)
            => string.Join(", ", values.Select(x => x));

        public static bool IsNullOrEmptyEx(this string str)
            => string.IsNullOrEmpty(str);

        public static bool VerifyHash(this string toBeVerfiedString, string hashString, string secret)
        {
            var generatedHashString = toBeVerfiedString.GenerateHashString(secret);
            if (generatedHashString != hashString)
                return false;
            return true;
        }

        public static string GenerateHashString(this string toBeHashedString, string secret)
        {
            var key = Encoding.ASCII.GetBytes(secret);
            using (HMACSHA256 hmac = new HMACSHA256(key))
            {
                var toBeVerfiedData = Encoding.ASCII.GetBytes(toBeHashedString);
                byte[] computedHash = hmac.ComputeHash(toBeVerfiedData);
                var genratedHashString = BitConverter.ToString(computedHash).Replace("-", string.Empty).ToLower();
                return genratedHashString;
            }
        }
    }
}
