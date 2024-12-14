 
//using Microsoft.EntityFrameworkCore; 
//using System.Threading.Tasks; 
//using TopOptions.Data;
//using TopOptions.Infrastructure.Moduls.Image;
//using TopOptions.Infrastructure.Moduls.MainStatisticss;
//using TopOptions.Models.DTOs.TopOptionSetting;
//using TopOptions.Models.Entities;
//using TopOptions.Models.Enums; 

//namespace TopOptions.Infrastructure.Moduls.MainStatisticss
//{
//    public class MainStatisticsService : IMainStatisticsService
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly IImageService _fileService;
//        public MainStatisticsService(ApplicationDbContext context, IImageService fileService)
//        {
//            _context = context;
//            _fileService = fileService;
//        } 
//        public async Task UpdateSettings(HomeSettingDto dto, string userId)
//        {
//            var setting = await _context.Setting.FirstOrDefaultAsync();
//            if (setting == null)
//            {
//                setting = new Setting();
//                await _context.Setting.AddAsync(setting);
//                await _context.SaveChangesAsync();
//            } 

//            _context.Setting.Update(setting);
//            await _context.SaveChangesAsync();
//        } 
//		public async Task<HomeSettingDto> GetHomeSettings()
//		{
//			var setting = await _context.Setting.FirstOrDefaultAsync();
//			if (setting == null)
//			{
//				setting = new  Setting();
//				await _context.Setting.AddAsync(setting);
//				await _context.SaveChangesAsync();
//			}
//			return new HomeSettingDto
//			{
//				FacebookLink = setting.FacebookLink,
//				InstgramLink = setting.InstgramLink,
//				TwitterLink = setting.TwitterLink,
//				TelegramLink = setting.TelegramLink,
//				SnapchatLink = setting.SnapchatLink, 
//				Email = setting.Email,
//				PhoneNumber = setting.PhoneNumber,
//				Address = setting.Address,
//				FirstBannerImagePath = setting.FirstBannerImagePath,
//				FirstBannerLink = setting.FirstBannerLink,
//				SecondBannerImagePath = setting.SecondBannerImagePath,
//				SecondBannerLink = setting.SecondBannerLink,

//			};
//		}
//		public async Task<TOSettingDto> GetSettings(SettingType type)
//		{
//			var setting = await _context.Setting.FirstOrDefaultAsync();
//			if (setting == null)
//			{
//				setting = new Setting();
//				await _context.Setting.AddAsync(setting);
//				await _context.SaveChangesAsync();
//			}
//			var res = new TOSettingDto();
//			switch (type)
//			{
//				case SettingType.About:
//					res.DescriptionAr = setting.AboutTopOptionsAr;
//					res.Title = setting.AboutTopOptionsAr;
//					res.TextDescriptionAr = setting.AboutTopOptionsAr;  
//					break;

//				case SettingType.PrivacyPolicy:
//					res.DescriptionAr = setting.PrivacyPolicyAr;
//					res.Title = setting.PrivacyPolicyAr;
//					res.TextDescriptionAr = setting.PrivacyPolicyAr;
//					break;
//				case SettingType.UsagePolicy:
//					res.DescriptionAr = setting.UsagePolicyAr;
//					res.Title = setting.UsagePolicyAr;
//					res.TextDescriptionAr = setting.UsagePolicyAr;
//					break;
//				case SettingType.TermsAndCondetions:
//					res.DescriptionAr = setting.TermsConditionsAr;
//					res.Title = setting.TermsConditionsAr;
//					res.TextDescriptionAr = setting.TermsConditionsAr;
//					break;
				 
//				default:
//					break;
//			}
//			res.Type = type;
//			return res;
//		}
//		public async Task UpdateSettings(TOSettingDto dto, string userId)
//		{
//			var setting = await _context.Setting.FirstOrDefaultAsync();
//			if (setting == null)
//			{
//				setting = new Setting();
//				await _context.Setting.AddAsync(setting);
//				await _context.SaveChangesAsync();
//			}

//			switch (dto.Type)
//			{
//				case SettingType.About:
//					setting.AboutTopOptionsAr = dto.DescriptionAr;
//					break;
//				case SettingType.PrivacyPolicy:
//					setting.PrivacyPolicyAr = dto.DescriptionAr;
//					break;
//				case SettingType.UsagePolicy:
//					setting.UsagePolicyAr = dto.DescriptionAr;
//					break;
//				case SettingType.TermsAndCondetions:
//					setting.TermsConditionsAr = dto.DescriptionAr;
//					break;
			 
//				default:
//					break;
//			}

//			_context.Setting.Update(setting);
//			await _context.SaveChangesAsync();
//		}


//	}
//}