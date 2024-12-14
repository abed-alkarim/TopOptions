using Microsoft.Extensions.Caching.Memory;  
using System;
using System.Collections.Generic; 
using System.Net.Http; 
using System.Threading.Tasks;   
using System.Linq; 
using Microsoft.Extensions.Options;  
using TopOptions.Models.ViewModels.Courses;
using TopOptions.Models.ViewModels.SpecificCourse;
using TopOptions.Models.DTOs.Helpers;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;

namespace TOOP.Infrastructure.Courses
{
    public class CourseService : ICourseService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private readonly string _apiKey;


        public CourseService(System.Net.Http.IHttpClientFactory httpClientFactory )
        {
            _httpClientFactory = httpClientFactory;
            
        }

        

        


        public async Task<List<CourseVM>> GetAllCourses()
        {
            var client = new RestClient("https://developers.teachable.com/v1/courses");
            var request = new RestRequest();
            request.AddHeader("accept", "application/json");
            request.AddHeader("apiKey", "c53bz5p205LWqCmOtIbRPRYGRPwponyQ");
            RestResponse response = await client.ExecuteAsync(request);
            var coursesJson = JsonConvert.DeserializeObject<CoursesJson>(response.Content);
            return coursesJson.courses;
        }
         
        //public async Task<SpecificCourseVM> Get5120(int course_id)
        //{
           

        //    var client = new RestClient($"https://developers.teachable.com/v1/courses/" + course_id);
        //    var request = new RestRequest();
        //    request.AddHeader("accept", "application/json");
        //    request.AddHeader("apiKey", "c53bz5p205LWqCmOtIbRPRYGRPwponyQ");
        //    RestResponse response = await client.ExecuteAsync(request);

        //    if (response.IsSuccessStatusCode)
        //    {
        //        var courseData = JsonConvert.DeserializeObject<SpecificCourseVM>(response.Content);

        //        // Make second API call to retrieve data from another table
        //        var client2 = new RestClient("https://your-api-endpoint.com/enrollments");
        //        var request2 = new RestRequest();
        //        request2.AddHeader("accept", "application/json");
        //        request2.AddHeader("apiKey", "your-api-key");
        //        RestResponse enrollmentResponse = await client2.ExecuteAsync(request2);

        //        if (enrollmentResponse.IsSuccessStatusCode)
        //        {
        //            var enrollmentData = JsonConvert.DeserializeObject<EnrollmentVM>(enrollmentResponse.Content);

        //            // Combine data from both API calls
        //            var combinedData = new CombinedDataVM
        //            {
        //                Course = courseData,
        //                Enrollments = enrollmentData
        //            };
        //            return combinedData;
        //        }
        //        else
        //        {
        //            throw new Exception($"Error retrieving enrollment data from the API {enrollmentResponse.StatusCode}");
        //        }
        //    }
        //    else
        //    {
        //        throw new Exception($"Error retrieving course data from the API {courseResponse.StatusCode}");
        //    }
            



        //}

        public async Task<SpecificCourseVM> Get(int course_id)
        {

            var client = new RestClient($"https://developers.teachable.com/v1/courses/" + course_id);
            var request = new RestRequest();
            request.AddHeader("accept", "application/json");
            request.AddHeader("apiKey", "c53bz5p205LWqCmOtIbRPRYGRPwponyQ");
            RestResponse response = await client.ExecuteAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var specificCourse = JsonConvert.DeserializeObject<SpecificCourseVM>(response.Content);
                specificCourse.author_bio = specificCourse.course.author_bio;
                specificCourse.lecture_sections = specificCourse.course.lecture_sections;
                specificCourse.id = specificCourse.course.id;

                return specificCourse;

            }
            else
            {
                throw new Exception($"Error retrieving course from the API {response.StatusCode}");
            }


        }

        public async Task<TopOptions.Models.ViewModels.SpecificCourse.SLectureVM> GetLecture(int CourseId, int LectureId)
        {
            var client = new RestClient($"https://developers.teachable.com/v1/courses/{CourseId}/lectures/{LectureId}");
            var request = new RestRequest();
            request.AddHeader("accept", "application/json");
            request.AddHeader("apiKey", "c53bz5p205LWqCmOtIbRPRYGRPwponyQ");
            RestResponse response = await client.ExecuteAsync(request);

            if (response.IsSuccessStatusCode)
            {
                //var lecture = JsonConvert.DeserializeObject<SLectureVM>(response.Content);

                var json = JObject.Parse(response.Content);
                var lecture = JsonConvert.DeserializeObject<SLectureVM>(json["lecture"].ToString());
                return lecture;
            }
            else
            {
                throw new Exception("Error retrieving course from the API");
            }
        }

        public async Task<CourseVM> GetEnrollmentCourse(int CourseId)
        {
            var client = new RestClient($"https://developers.teachable.com/v1/courses/{CourseId}/enrollments");
            var request = new RestRequest();
            request.AddHeader("accept", "application/json");
            request.AddHeader("apiKey", "c53bz5p205LWqCmOtIbRPRYGRPwponyQ");
            RestResponse response =await client.ExecuteAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<CourseVM>(response.Content);

            }
            else
            {
                throw new Exception("Error retrieving course from the API"+ response.StatusCode);
            }
        }






    }
    public class CoursesJson
    {
        public List<CourseVM> courses { get; set; }
    }
   
} 