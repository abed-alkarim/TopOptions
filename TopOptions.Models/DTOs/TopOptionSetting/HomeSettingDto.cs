using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.TopOptionSetting
{
    public class HomeSettingDto
    {
		public string PhoneNumber { get; set; }
		public string Email { get; set; }
		public string FacebookLink { get; set; }
		public string InstgramLink { get; set; }
		public string TwitterLink { get; set; }
		public string SnapchatLink { get; set; }
		public string TelegramLink { get; set; }
		public string TONotesAr { get; set; } 
		public string Address { get; set; }
		public IFormFile FirstBannerImage { get; set; }
		public string SecondBannerLink { get; set; }
		public IFormFile SecondBannerImage { get; set; }
		public string FirstBannerLink { get; set; }
		public string SecondBannerImagePath { get; set; }
		public string FirstBannerImagePath { get; set; }

	}
}
