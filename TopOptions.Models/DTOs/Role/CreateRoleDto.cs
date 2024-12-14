using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Role
{
    public class CreateRoleDto
    {
   

        [Required]
        public string NameAr { get; set; }
        [Required]
        public string NameEn { get; set; }
        public string Permissions { get; set; }
        public int? UserId { get; set; }

    }
}
