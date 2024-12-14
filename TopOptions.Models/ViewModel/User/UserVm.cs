using TopOptions.Models.Enums;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Models.ViewModels.User
{
   public class UserVm
    {
        public string Id { get; set; }
		public bool IsActive { get; set; }
		public string CreatedAt { get; set; }
		public string FullName { get; set; }
		public string UserType { get; set; }
		public int? RolesId { get; set; } 
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
        public string UserPassword { get; set; } 
		public bool IsLocked { get; set; }
		public DateTime LastSeen { get; set; } 
        public string CreatedBy { get; set; }
		public string UpdatedBy { get; set; }
		public DateTime? UpdatedAt { get; set; } 
		public PurchaseCoursePlanHistoriesVm PurchaseCourseVm { get; set; }
		public PurchaseProductPlanHistoryVm PurchaseProductVm { get; set; }





	}
	public class UserProfileVm
	{
        public string Id { get; set; }
		public bool IsActive { get; set; }
		public string Email { get; set; }
		public string FullName { get; set; }
		public UserType UserType { get; set; }
		public string CurrentPassword { get; set; }
		public string NewPassword { get; set; }
		public string VerfiyPassword { get; set; }
		public string PhoneNumber { get; set; }
		public DateTime DOP { get; set; }
	}
}
