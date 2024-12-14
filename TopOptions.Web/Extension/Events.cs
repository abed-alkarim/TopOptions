using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TopOptions.Web
{
    public class Events
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("country")]
        public Country Country { get; set; }

        [JsonProperty("importance")]
        public string Importance { get; set; }

        [JsonProperty("sources")]
        public List<Source> Sources { get; set; }
    }
    public class Country
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("iso")]
        public string ISO { get; set; }
    }
    public class Source
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }
    }
}
