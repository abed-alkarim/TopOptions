using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Const
{
    public static class ResponseConst
    {
        public static object GetSuccessResponse(string message, string link = null)
        {
            return new { status = 1, msg = "s: " + message, redirect = link, close = 1 };
        }
        public static object GetErrorResponse(string message)
        {
            return new { status = 0, msg = "e: " + message, close = 1 };
        }
        public static object GetWarnResponse(string message)
        {
            return new { status = 1, msg = "w: " + message, close = 1 };
        }
        public static object GetValidationErrorResponse(string message, object errors = null)
        {
            return new { status = 0, msg = "e: " + message, errors = errors, close = 0 };
        }
    }
}
