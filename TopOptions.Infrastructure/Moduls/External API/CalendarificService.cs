//using Calendarific.NetClient;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks; 
//namespace TopOptions.Infrastructure.Moduls.External_API
//{
//    public class CalendarificService
//    {
//        private readonly CalendarificClient _client;

//        public CalendarificService(string apiKey)
//        {
//            _client = new CalendarificClient(apiKey);
//        }

//        public async Task<Holiday[]> GetHolidays(int year, string country)
//        {
//            var result = await _client.GetHolidaysAsync(year, country);
//            return result.Response.Holidays;
//        }
//    }
//}
