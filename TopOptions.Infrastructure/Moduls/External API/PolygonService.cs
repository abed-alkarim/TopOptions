//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.Http;
//using System.Net.Http.Headers;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace TopOptions.Infrastructure.Moduls.External_API
//{
//   public class PolygonService
//    {
//        private readonly HttpClient _httpClient;
//        private readonly string _apiKey;

//        public PolygonService(HttpClient httpClient, IConfiguration configuration)
//        {
//            _httpClient = httpClient;
//            _apiKey = configuration["Polygon:ApiKey"];

//            // Set authorization header
//            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
//        }

//        public async Task<decimal> GetLatestStockPriceAsync(string ticker)
//        {
//            var response = await _httpClient.GetAsync($"/v2/aggs/ticker/{ticker}/prev");

//            if (!response.IsSuccessStatusCode)
//            {
//                throw new HttpRequestException($"Failed to retrieve stock price for {ticker}: {response.StatusCode}");
//            }

//            var json = await response.Content.ReadAsStringAsync();
//            var result = JsonSerializer.Deserialize<PolygonApiResponse>(json);

//            return result.Results.First().C;
//        }

//        private class PolygonApiResponse
//        {
//            public List<PolygonApiResult> Results { get; set; }
//        }

//        private class PolygonApiResult
//        {
//            public decimal C { get; set; }
//        }
//    }
//}
