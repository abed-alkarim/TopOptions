 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Infrastructure.Moduls.HttpRequests;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.User;
using TopOptions.Models.Enums;

namespace TopOptions.Infrastructure.Moduls.TapPayments
{
	public interface ITapPaymentService
	{
		public  Task ArchiveExpiredProductPlansAsync(); 
        public Task ArchiveExpiredCoursePlansAsync();


		public Task<bool> DeleteUserProductPlan(string id, string userEmail);
		public Task<bool> DeleteUserCoursePlan(string id, string userEmail);


		

		public Task<string> CreateTapUrlCoursePayment(int planId,  string userId ,string url);
		public Task<string> CreateTapUrlPrdouctPayment(int planId,  string userId ,string url);
		 
		public Task CheckProductPayment(ResponseChargeApi dto);
		public Task CheckCoursePayment(ResponseChargeApi dto);




		public Task<bool> UpgradeProduct(UpgradeProductDto dto, string CreatedBy);
		public Task<bool> UpdateProduct(UpgradeProductDto dto, string CreatedBy);
		 
		public Task<bool> UpgradeCourse(UpgradeCourseDto dto, string CreatedBy);
		public Task<bool> UpdateCourse(UpgradeCourseDto dto, string CreatedBy);



		DateTime? GetPlanEndDate(PlanPeriod? period); 
		Task<ResponseDto> CoursesArchived(Pagination pagination, Query query);
		Task<ResponseDto> ProductArchived(Pagination pagination, Query query);
		Task<ResponseDto> GetAll(Pagination pagination, Query query, bool isProductPlans);
	}
}
