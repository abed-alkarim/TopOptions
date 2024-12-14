 
 using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TOOP.Infrastructure.Courses;
using TopOptions.Data;
using TopOptions.Models.ViewModel;
using TopOptions.Web.Utility;
using TopOptions.Models.ViewModel.HomePage;
using System.Net.Http.Json;

namespace TopOptions.Web.Controllers
{
    [Authorize]
    public class CoursesController : BaseController
    {
 
        private readonly ICourseService _CoursesService;
        private readonly HttpClient _httpClient; 

        public CoursesController(ApplicationDbContext context, ICourseService ICourseService, HttpClient httpClient) : base(context)
        {
             
            _CoursesService = ICourseService;
            _httpClient = httpClient;

        }

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            CourseVm model = new CourseVm();
            model.CoursePlan = _context.CoursePlan.Where(s => s.IsActive == true).FirstOrDefault();
            return View(model);
        }

        public async Task<string> GetVideos(int page, int limit, string tags)
        {
            var requestUri = $"https://www.vdocipher.com/api/videos?page=1&limit=20&tags={tags}";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
            request.Headers.Add("Authorization", $"Apisecret M8BpvEDdsKNl8QlovJqvam2fs3vFeA9LNKcgJOC1hEsfGrsl6MvMXXFUhry9CJYa");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to retrieve videos: {response.StatusCode}");
            }

            var content = await response.Content.ReadAsStringAsync();

            return content;
        }





        public async Task<string> GetVideoDetails(string videoId)
        {
            var requestUri = $"https://www.vdocipher.com/api/videos/{videoId}";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
            request.Headers.Add("Authorization", $"Apisecret M8BpvEDdsKNl8QlovJqvam2fs3vFeA9LNKcgJOC1hEsfGrsl6MvMXXFUhry9CJYa");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to retrieve video details: {response.StatusCode}");
            }

            var content = await response.Content.ReadAsStringAsync();

            return content;
        }

        public async Task<IActionResult> LectureDetails(string id)
        { 
            LectureDetailsVm model = new LectureDetailsVm();
            model.VideoId = id;
            return View(model); 
        }
         
        [HttpPost("/videos/{videoId}/otp")]
        public async Task<ActionResult> GetVideoOtp(string videoId, [FromBody] VideoOtpRequestModel model)
        {
            // Call the VdoCipher API to retrieve the OTP for the video
            // Replace YOUR_API_KEY with your actual API key
            var apiKey = "M8BpvEDdsKNl8QlovJqvam2fs3vFeA9LNKcgJOC1hEsfGrsl6MvMXXFUhry9CJYa";
            var apiUrl = $"https://www.vdocipher.com/api/videos/{videoId}/otp";

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Apisecret", apiKey);

            var response = await httpClient.PostAsJsonAsync(apiUrl, model);

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest();
            }

            // Parse the response and return the OTP
            var content = await response.Content.ReadAsStringAsync();
            var otpResponse = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(content);

            return Json(otpResponse);
        }




         
    }
    
    public class VideoOtpRequestModel
    {
        public int Ttl { get; set; }
        public int ForcedBitrate { get; set; }
        public string Annotate { get; set; }
        public int Nocdn { get; set; }
        public string Whitelisthref { get; set; }
        public string IpGeoRules { get; set; }
    }
    public class OtpResponse
    {
        public string Otp { get; set; }
        public string PlaybackInfo { get; set; }
    }
}
 