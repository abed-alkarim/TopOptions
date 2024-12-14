using TopOptions.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.Permission
{
    public class PermissionDto
    {
        [Required]
        public string Name { get; set; }
        public string Key { get; set; }
        public List<PermissionDto> Permissions { get; set; }
    }
}
