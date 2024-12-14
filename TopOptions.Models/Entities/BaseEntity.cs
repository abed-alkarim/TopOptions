using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Entities
{
    public class BaseEntity
    { 
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy, dd MMM}", ApplyFormatInEditMode = true)]
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDelete { get; set; }
        public bool IsActive { get; set; }  
        public BaseEntity()
        {
            CreatedAt = DateTime.Now;
            IsDelete = false;
            IsActive = true;
        }
    }
}
