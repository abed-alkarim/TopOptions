using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Enums;
namespace TopOptions.Models.DTOs.User
{
   public class UpdateUserDto : CreateUserDto
    {
        public string Id { get; set; }
    }


    public class UpgradeProductDto
    {
        public string Id { get; set; }

  
        [Required(ErrorMessage = "حقل الخطة إجباري ")]
        public int ProductPlanId { get; set; }


        [Required(ErrorMessage = " حقل المدة إجباري  ")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب أن تكون المدة أكبر أو يساوي 1 ")]

        public int Duration { get; set; }

    }
    public class UpgradeCourseDto
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "حقل الخطة إجباري ")]
        public int CoursePlanId { get; set; }


        [Required(ErrorMessage = " حقل المدة إجباري  ")]

        [Range(1, int.MaxValue, ErrorMessage = "يجب أن تكون المدة أكبر أو يساوي 1 ")]
        public int CourseDuration { get; set; }

    }
    
    
    public class UpgradeUserDto
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "حقل الخطة إجباري ")]
        public int CoursePlanId { get; set; }


        [Required(ErrorMessage = "حقل الخطة إجباري ")]
        public int ProductPlanId { get; set; }


        [Required(ErrorMessage = " حقل المدة إجباري  ")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب أن تكون المدة أكبر أو يساوي 1 ")]

        public int Duration { get; set; }

        [Required(ErrorMessage = " حقل المدة إجباري  ")]

        [Range(1, int.MaxValue, ErrorMessage = "يجب أن تكون المدة أكبر أو يساوي 1 ")]
        public int CourseDuration { get; set; }
        public PlanType PlanType { get; set; }
    }

}
