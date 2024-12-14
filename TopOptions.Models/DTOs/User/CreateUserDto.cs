using TopOptions.Models.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TopOptions.Models.DTOs.User
{
    public class CreateUserDto
    {
        [Required]
        public string FullName { get; set; }
		[Required]
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public bool? NeedToChangePassword { get; set; }
        public bool? IsActive { get; set; }
         public int? RolesId { get; set; }
        public IFormFile ProfilePhoto { get; set; }
        public string Password { get; set; }


        public ICollection<SelectListItem> RoleDrop { get; set; }
    }
}
