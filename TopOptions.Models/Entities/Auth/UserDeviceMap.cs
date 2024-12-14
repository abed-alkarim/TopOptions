using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Entities.Auth
{
    public class UserDeviceMap:BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public string DeviceId { get; set; }

        public DateTime LastLogin { get; set; }
        public DateTime? LastHeartbeatTime { get; set; }
    }
}
