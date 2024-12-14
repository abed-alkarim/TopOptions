 
using System.Collections.Generic;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.User;

namespace TopOptions.Infrastructure.Moduls.StoresHomePage
{
    public interface IUsersHomePageService
    {
         Task<UserProfileHomePageDto> GetProfile(string userId);
         Task UpdateProfile(UserProfileHomePageDto dto, string userId);
         //Task<UserNotificationHomePageDto> GetSettings(string userId);
         //Task UpdateSettings(UserNotificationHomePageDto dto, string userId);
 		Task<bool> UploadUserImage(UploadUserImageDto dto, string userId);

	}
}
