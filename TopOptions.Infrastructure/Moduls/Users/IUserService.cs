

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.User;
using TopOptions.Models.Enums;
using TopOptions.Models.ViewModels.User;

namespace TopOptions.Infrastructure.Moduls.Users
{
    public interface IUserService
    {
        Task<ResponseDto> GetAll(Pagination pagination, bool IsFromManegent , Query query);
        public Task<UpdateUserDto> Get(string id); 
        public Task<UserVm> Details(string id); 
        public Task<UpgradeProductDto> GetForProductPlan(string id); 
        public Task<UpgradeCourseDto> GetForCoursePlan(string id);
        public Task<UserVm> Create(CreateUserDto dto, UserType userType, string userId);
        public Task<bool> Update(UpdateUserDto dto, UserType userType, string userId);
        public Task<bool> Delete(string id, string userId);
        public Task<bool> DeleteRole(string id, string userId);

        
        public Task<bool> Active(string id ,string userId);
        public Task<bool> UpdateUser(string id ,string userId);
        public Task<UserProfileVm> UserProfile(string id);
        public Task<bool> UpdateProfile(string id, UserProfileVm dto);
        public Task<bool> ChangePassword(string id, UserProfileVm dto);
        public Task<bool> CheckEmail(string email);


      

    }
}
