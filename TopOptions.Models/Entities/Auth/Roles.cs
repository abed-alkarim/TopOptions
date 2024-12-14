using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Auth;
using TopOptions.Models.Entities;
using TopOptions.Models.Enums;

namespace TopOptions.Models.Moduls.Auth
{
   public class Roles:BaseEntity
    {
 
        public int Id { get; set; } 
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string Permissions { get; set; }
        public int? UserId { get; set; }
        public UserType UserType { get; set; }
        public List<TopOptionsUser> Users { get; set; }

    }
}
