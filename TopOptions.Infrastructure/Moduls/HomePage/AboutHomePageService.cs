 
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using TopOptions.Data;
//using TopOptions.Models.Enums;
//using TopOptions.Models.ViewModels.HomePage;

//namespace TopOptions.Infrastructure.Moduls.HomePage
//{
//    public class AboutHomePageService : IAboutHomePageService
//    {
//        private readonly ApplicationDbContext _context;

//        public AboutHomePageService(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<List<FAQHomeVm>> GetFAQ()
//        {
//            return await _context.FAQ.Where(x => !x.IsDelete )
//                 .Select(x => new FAQHomeVm
//                 {
//                     Name =  x.Name,
//                     Answer = x.Answer
//                 }).ToListAsync();
//        }

//        public async Task<HomeTOOPSettingVm> GetSettings(SettingType type)
//        {
//            var setting = await _context.Setting.FirstOrDefaultAsync();
//            var res = new HomeTOOPSettingVm();
//            if (setting != null)
//            {
//                switch (type)
//                {
//                    case SettingType.About:
//                        res.Description =  setting.AboutTopOptionsAr;
//                        res.OurGoals =  setting.OurGoals;
//                        break;
//                    case SettingType.PrivacyPolicy:
//                        res.Description =  setting.PrivacyPolicyAr;
//                        break;
//                    case SettingType.UsagePolicy:
//                        res.Description = setting.PrivacyPolicyAr;
//                        break;
//                    case SettingType.TermsAndCondetions:
//                        res.Description =setting.TermsConditionsAr;
//                        break;
//                    default:
//                        break;
//                }
//            }
//            return res;
//        }
//    }
//}
