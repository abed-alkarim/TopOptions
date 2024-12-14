using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TopOptions.Infrastructure.Moduls.Polygon
{
    public class PolygonService : IPolygonService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public PolygonService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration.GetValue<string>("Polygon:ApiKey");

            _httpClient.BaseAddress = new Uri("https://api.polygon.io/");
        }

        public async Task<decimal> GetLatestStockPriceAsync(string ticker)
        {
            var url = $"/v2/aggs/ticker/{ticker}/prev";
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var latestPriceResponse = System.Text.Json.JsonSerializer.Deserialize<PolygonLatestPriceResponse>(json);

                if (latestPriceResponse.Results.Count > 0)
                {
                    return latestPriceResponse.Results[0].ClosePrice;
                }
            }

            return 0m;
        }


        //private readonly string _apiKey;
        //private readonly string _baseUrl;
        //private readonly HttpClient _httpClient;

        //public PolygonService(IConfiguration configuration, HttpClient httpClient)
        //{
        //    _apiKey = configuration["Polygon:ApiKey"];
        //    _baseUrl = configuration["Polygon:BaseUrl"];
        //    _httpClient = httpClient;
        //}


        //public async Task<decimal> GetLatestStockPriceAsync(string ticker)
        //{
        //    var response = await _httpClient.GetAsync($"/v2/aggs/ticker/{ticker}/prev");
        //    response.EnsureSuccessStatusCode();

        //    var json = await response.Content.ReadAsStringAsync();
        //    var result = JsonSerializer.Deserialize<PolygonApiResponse>(json);

        //    return result.Results[0].C;
        //}

        //private class PolygonApiResponse
        //{
        //    public List<PolygonApiResult> Results { get; set; }
        //}

        //private class PolygonApiResult
        //{
        //    public decimal C { get; set; }
        //}
    }
}
