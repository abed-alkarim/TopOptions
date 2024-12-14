using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.HomePage;
using TopOptions.Models.Entities.Analysis;
using TopOptions.Models.Entities.NewRecommendations;
using TopOptions.Models.Entities.SingleRecommendations;
using TopOptions.Models.Entities.Stock;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.ClientPortal;
using TopOptions.Models.ViewModel.HomePage;
using System.Net.Http;
using TopOptions.Web.Models;
using TopOptions.Models.Enums;
using Microsoft.AspNetCore.Http;

namespace TopOptions.Web.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IHomePageService _IHomePageService;
        private readonly HttpClient _httpClient;

        public HomeController(IHomePageService IHomePageService, HttpClient httpClient, ApplicationDbContext context) : base(context)
        {
            _IHomePageService = IHomePageService;
            _httpClient = httpClient;

        }

        public async Task<IActionResult> test()
        {
            var mostRecentRecords = new List<dynamic>();

            var stock = _context.Stock.Where(d => d.IsActive == true && !d.IsDelete && d.ProductStatus == ProductStatus.Open).Include(d => d.Symbol).OrderByDescending(x => x.CreatedAt).FirstOrDefault();
            if (stock != null) mostRecentRecords.Add(stock);

            var analysis = _context.AnalyticsProduct.Where(d => d.IsActive == true && !d.IsDelete).OrderByDescending(x => x.CreatedAt).FirstOrDefault();
            if (analysis != null) mostRecentRecords.Add(analysis);

            var single = _context.SingleRecommendation.Where(d => d.IsActive == true && !d.IsDelete && d.ProductStatus == ProductStatus.Open).Include(d => d.Symbol).Include(d => d.SingleType).OrderByDescending(x => x.CreatedAt).FirstOrDefault();
            if (single != null) mostRecentRecords.Add(single);

            var strategy = _context.SCRecommendations.Where(d => d.IsActive == true && !d.IsDelete && d.ProductStatus == ProductStatus.Open).Include(d => d.Symbol).Include(d => d.Side).Include(d => d.Type).OrderByDescending(x => x.CreatedAt).FirstOrDefault();
            if (strategy != null) mostRecentRecords.Add(strategy);

            var viewModel = new HomePageVM
            {
                ProductPlan = _context.ProductPlan.FirstOrDefault(d => d.IsActive == true && !d.IsDelete),
                CoursePlan = _context.CoursePlan.FirstOrDefault(d => d.IsActive == true && !d.IsDelete),
                SliderList = _context.Sliders.Where(d => d.IsActive == true && !d.IsDelete).OrderByDescending(d => d.CreatedAt).ToList(),
                AdsList = _context.Adss.Where(d => d.IsActive == true && !d.IsDelete).OrderByDescending(d => d.CreatedAt).Take(3).ToList(),
                FAQList = _context.FAQ.Where(d => d.IsActive == true && !d.IsDelete).OrderByDescending(d => d.CreatedAt).Take(5).ToList(),
                AnalysesList = _context.AnalyticsProduct.Where(d => d.IsActive == true && !d.IsDelete).OrderByDescending(d => d.CreatedAt).ToList(),
                AllRecords = mostRecentRecords.Take(4).ToList() // only include the latest 4 records
            };

            return Json(viewModel);
        }
        public async Task<IActionResult> Index()
        {

            var mostRecentRecords = new List<dynamic>();

            var stock = _context.Stock.Include(d => d.Symbol).OrderByDescending(x => x.CreatedAt).FirstOrDefault();

            if (stock != null) mostRecentRecords.Add(stock);

            var analysis = _context.AnalyticsProduct.OrderByDescending(x => x.CreatedAt).FirstOrDefault();
            if (analysis != null) mostRecentRecords.Add(analysis);

            var single = _context.SingleRecommendation.Include(d => d.Symbol).Include(d => d.SingleType).OrderByDescending(x => x.CreatedAt).FirstOrDefault();
            if (single != null) mostRecentRecords.Add(single);

            var strategy = _context.SCRecommendations.Include(d => d.Symbol).Include(d => d.Type).OrderByDescending(x => x.CreatedAt).FirstOrDefault();
            if (strategy != null) mostRecentRecords.Add(strategy);

            var viewModel = new HomePageVM
            {
                ProductPlan = _context.ProductPlan.FirstOrDefault(d => d.IsActive == true && !d.IsDelete),
                CoursePlan = _context.CoursePlan.FirstOrDefault(d => d.IsActive == true && !d.IsDelete),
                SliderList = _context.Sliders.Where(d => d.IsActive == true && !d.IsDelete).ToList(),
                AdsList = _context.Adss.Where(d => d.IsActive == true && !d.IsDelete).OrderByDescending(d => d.CreatedAt).Take(3).ToList(),
                BlogList = _context.Blog.Where(d => d.IsActive == true && !d.IsDelete).OrderByDescending(d => d.CreatedAt).Take(5).ToList(),
                AnalysesList = _context.AnalyticsProduct.Where(d => d.IsActive == true && !d.IsDelete).OrderByDescending(d => d.CreatedAt).Take(6).ToList(),
                AllRecords = mostRecentRecords
            };

            return View(viewModel);
        }

        [HttpPost]
        [Route("api/heartbeat")]
        public IActionResult Heartbeat()
        {

            var deviceIdentifier = HttpContext.Session.GetString("DeviceIdentifier");

            if (string.IsNullOrEmpty(UserId) || string.IsNullOrEmpty(deviceIdentifier))
            {
                return Unauthorized();
            }

            var userDeviceMap = _context.UserDeviceMap
                .FirstOrDefault(m => m.UserId == UserId && m.DeviceId == deviceIdentifier);

            if (userDeviceMap == null)
            {
                return Unauthorized();
            }

            userDeviceMap.LastHeartbeatTime = DateTime.UtcNow;
            _context.SaveChanges();

            return Ok();
        }
        public async Task<IActionResult> GetLatestExchangeRates()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                // this link for some currenct 
                RequestUri = new Uri("https://api.apilayer.com/exchangerates_data/latest?symbols=USD,EUR,GBP,SAR,KWD,AED&base=USD"),

                // this link get all curency based on doller
                //RequestUri = new Uri("https://api.apilayer.com/exchangerates_data/latest?symbols=&base=USD"),

                Headers =
        {
            { "apikey", "0IpvgA2nM5nZOF9a4xLYi1zvbELayvxF" },
        },
            };
            using (var response = await client.SendAsync(request))
            {
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
                else
                {
                    return StatusCode((int)response.StatusCode);
                }
            }
        }

        public async Task<IActionResult> GetTickerNews()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                // this link for some currenct  
                RequestUri = new Uri("https://www.alphavantage.co/query?function=NEWS_SENTIMENT&tickers=&apikey=MMVRRC9I0IC2VXC0"),
            };
            using (var response = await client.SendAsync(request))
            {
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
                else
                {
                    return StatusCode((int)response.StatusCode);
                }
            }
        }
        public async Task<IActionResult> GetTickerNewsv2()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                // this link for some currenct  
                RequestUri = new Uri("https://www.alphavantage.co/query?function=NEWS_SENTIMENT&tickers=&apikey=Q6JDVOG3REKUQAC3"),
            };
            using (var response = await client.SendAsync(request))
            {
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
                else
                {
                    return StatusCode((int)response.StatusCode);
                }
            }
        }
        public async Task<IActionResult> GetCopmaniesValues()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol=TSLA&apikey=RX1WAU7DIAK7G06I"),
            };
            using (var response = await client.SendAsync(request))
            {
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
                else
                {
                    return StatusCode((int)response.StatusCode);
                }
            }
        }

        public async Task<IActionResult> GetgoldValues()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://www.alphavantage.co/query?function=GLOBAL_QUOTE&symbol=gold&apikey=RX1WAU7DIAK7G06I"),
            };
            using (var response = await client.SendAsync(request))
            {
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Content(result, "application/json");
                }
                else
                {
                    return StatusCode((int)response.StatusCode);
                }
            }
        }
        public async Task<IActionResult> SignIn()
        {
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
