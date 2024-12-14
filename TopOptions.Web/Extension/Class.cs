using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TopOptions.Web.Extension
{
    public class CalendarificResponse
    {
        public Meta Meta { get; set; }
        public List<Holiday> Holidays { get; set; }
    }

    public class Meta
    {
        public int Code { get; set; }
    }

    public class Holiday
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Date { get; set; }
        public string Country { get; set; }
        public string Type { get; set; }
    }
}
