 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;

namespace TOOP.Infrastructure.Utility
{
    public static class NumberHelper
    {
        public static string GenerateNumber(ItemType type)
        {
            var code = type.ToString().Substring(0, 1) + "-";
            Random r = new Random();
            var number = r.Next(1000000, 9999999);
            return code + number;
        }
    }
}
