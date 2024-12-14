using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TopOptions.Web.Utility
{
    public class Video
    {
        public string VideoId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public string PosterUrl { get; set; }
        public int Length { get; set; }
        public int Duration { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string Status { get; set; }

    }
}
