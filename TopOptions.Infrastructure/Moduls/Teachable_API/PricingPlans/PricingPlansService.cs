using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.ViewModels.PricingPlans;

namespace TOOP.Infrastructure.PricingPlans
{
    public class PricingPlansService: IPricingPlansService
    {
        private readonly System.Net.Http.IHttpClientFactory _httpClientFactory;
        public PricingPlansService(System.Net.Http.IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IEnumerable<PricingPlansVM>> GetAll()
        {
            var client = _httpClientFactory.CreateClient();
            //client.DefaultRequestHeaders.Add("apiKey", apikey);

            var response = await client.GetAsync("/pricing_plans");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var res = JsonConvert.DeserializeObject<IEnumerable<PricingPlansVM>>(json);

                return res;
            }
            else
            {
                throw new Exception("Error retrieving courses from the API");
            }
        }
        public async Task<PricingPlansVM> Get(int pricing_plan_id)
        {
            var client = _httpClientFactory.CreateClient();
            //client.DefaultRequestHeaders.Add("apiKey", apikey);

            var response = await client.GetAsync($"/pricing_plans/{pricing_plan_id}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var res = JsonConvert.DeserializeObject<PricingPlansVM>(json);
                return res;
            }
            else
            {
                throw new Exception("Error retrieving data from the API");
            }
        }

    }
}
