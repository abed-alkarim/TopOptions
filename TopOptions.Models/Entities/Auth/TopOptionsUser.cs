using Microsoft.AspNetCore.Identity;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 
using TopOptions.Models.Moduls.Auth;
using TopOptions.Models.Enums;
using TopOptions.Models.Entities.Plan;

namespace TopOptions.Models.Auth
{
   public class TopOptionsUser: Microsoft.AspNetCore.Identity.IdentityUser
    {
        public string FullName { get; set; }
        public string UserPassword { get; set; }
        public string? ImagePath { get; set; }
        public UserType UserType { get; set; }
        public bool IsActive { get; set; }

        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DateOfBirdth { get; set; }
        public bool IsDelete { get; set; }


        public int? ProductPlanId { get; set; }
        [ForeignKey(nameof(ProductPlanId))]
        public ProductPlan? ProductPlan { get; set; }

        public int? CoursePlanId { get; set; }
        [ForeignKey(nameof(CoursePlanId))]
        public CoursePlan? CoursePlan { get; set; }



        public int? RolesId { get; set; }
        [ForeignKey(nameof(RolesId))]
        public Roles Roles { get; set; }


        public bool IsLocked { get; set; }
        public DateTime LastSeen { get; set; }
        public bool IsOnline { get; set; }


        public bool IsFromManagement { get; set; }
    }
}
