using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TopOptions.Models.Auth;
using TopOptions.Models.Enums;
using TopOptions.Models.Moduls.Auth;

namespace TopOptions.Data
{
    public static class DbSeeder
    {
        public static IHost SeedDb(this IHost webHost)
        {
            using (var scope = webHost.Services.CreateScope())
            {
                try
                {
                    var HasilaDbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); 
                    var _userManager  = scope.ServiceProvider.GetService<UserManager<TopOptionsUser>>();
                    HasilaDbContext.SeedRole().Wait();
                    HasilaDbContext.SeedAdmin(_userManager).Wait();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    throw;
                }
            }
            return webHost;
        }
        public static async Task SeedRole(this ApplicationDbContext context)
        {
            if (await context.Role.AnyAsync())
                return;
            var role = new Roles()
            {
               NameAr = "Admin",
               NameEn = "Admin",
               IsActive = true,
               IsDelete =false,
               CreatedAt =DateTime.Now,

               CreatedBy = "System",

               Permissions = "Slider,Create_Slider,Update_Slider,Delete_Slider,Active_Slider,Ads,Create_Ads,Update_Ads,Delete_Ads,Active_Ads,Stock,Create_Stock,Update_Stock,Delete_Stock,Active_Stock,Ticket,Create_Ticket,Update_Ticket,Delete_Ticket,Active_Ticket,Users,Create_Users,Update_Users,Delete_Users,Active_Users,FAQ,Create_FAQ,Update_FAQ,Delete_FAQ,Active_FAQ,Accessories,Create_Accessories,Update_Accessories,Delete_Accessories,Active_Accessories,Show_Accessories,Archives,SingleRecommendations_Archives,MultiRecommendations_Archives,Stocks_Archives,Analysis,Create_Analysis,Update_Analysis,Delete_Analysis,Active_Analysis,Contact,Delete_Contact,Show_Contact,SingleRecommendations,Create_SingleRecommendations,Update_SingleRecommendations,Delete_SingleRecommendations,Active_SingleRecommendations,StrategicRecommendations,Create_StrategicRecommendations,Update_StrategicRecommendations,Delete_StrategicRecommendations,Country_StrategicRecommendations,Active_StrategicRecommendations,Role,Create_Role,Update_Role,Delete_Role,Active_Role,IsDefult_Role,GeneralSettings,Update_GeneralSettings,Plan,Create_Plan,Update_Plan,Delete_Plan,Active_Plan,HomePage,Courses,Blogs,Create_Blogs,Update_Blogs,Delete_Blogs,Active_Blogs,SocialLinks,Create_SocialLinks,Update_SocialLinks,Delete_SocialLinks,Active_SocialLinks"
            };
             context.Role.Add(role);
            await context.SaveChangesAsync();
        }
        public static async Task SeedAdmin(this ApplicationDbContext userManager, UserManager<TopOptionsUser> _userManager)
        {
            if (await userManager.Users.AnyAsync(x=> x.UserType == UserType.Admin))
                return;
            var user = new TopOptionsUser()
            {
                Email = "admin@top-options.com",
                UserName = "admin@top-options.com",
                UserType = UserType.Admin,
                FullName = "Admin",
                IsDelete = false,
                IsLocked = false ,
                ProductPlanId = null,   

                IsFromManagement = true,
                PhoneNumberConfirmed = true,
                EmailConfirmed =true,
                IsActive = true,
                UserPassword = "admin@top-options.com",
                RolesId = 1,
                ImagePath = ""
            };
            await _userManager.CreateAsync(user , "admin@top-options.com");
            await userManager.SaveChangesAsync();
        }
    }
}
