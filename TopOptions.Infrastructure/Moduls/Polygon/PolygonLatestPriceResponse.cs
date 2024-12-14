using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TopOptions.Infrastructure.Moduls.Polygon
{
    public class PolygonLatestPriceResponse
    {
        [JsonPropertyName("ticker")]
        public string Ticker { get; set; }

        [JsonPropertyName("results")]
        public List<PolygonAggResult> Results { get; set; }
    }

    public class PolygonAggResult
    {
        [JsonPropertyName("o")]
        public decimal OpenPrice { get; set; }

        [JsonPropertyName("h")]
        public decimal HighPrice { get; set; }

        [JsonPropertyName("l")]
        public decimal LowPrice { get; set; }

        [JsonPropertyName("c")]
        public decimal ClosePrice { get; set; }

        [JsonPropertyName("v")]
        public long Volume { get; set; }

        [JsonPropertyName("t")]
        public long Timestamp { get; set; }
    }
}
