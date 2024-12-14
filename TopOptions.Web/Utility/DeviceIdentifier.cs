using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Web.Utility
{
    public static class DeviceIdentifier
    {
        private const string SessionKeyName = "DeviceIdentifier";

        public static string GetDeviceIdentifier(ISession session, string userAgent)
        {
            // Try to get the device identifier from session data
            var deviceIdentifier = session.GetString(SessionKeyName);

            if (deviceIdentifier == null)
            {
                // Generate a unique hash based on the user agent string
                using (var sha256 = SHA256.Create())
                {
                    var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(userAgent));
                    deviceIdentifier = Convert.ToBase64String(hash);
                }

                // Store the device identifier in session data
                session.SetString(SessionKeyName, deviceIdentifier);
            }

            return deviceIdentifier;
        }
    }
}