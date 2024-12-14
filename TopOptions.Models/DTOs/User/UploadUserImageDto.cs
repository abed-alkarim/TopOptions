using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.DTOs.User
{
	public class UploadUserImageDto
	{
		public IFormFile Image { get; set; }
	}
}
