using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.Courses
{
    public class LectureVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Position { get; set; }
        public bool IsPublished { get; set; }
        public int LectureSectionId { get; set; }
        public List<AttachmentVM> Attachments { get; set; }

    }
}
