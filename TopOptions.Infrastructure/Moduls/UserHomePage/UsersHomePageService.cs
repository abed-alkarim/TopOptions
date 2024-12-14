using AutoMapper;



using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Models.Auth;
using TopOptions.Models.DTOs.User;

namespace TopOptions.Infrastructure.Moduls.StoresHomePage
{

	public class UsersHomePageService : IUsersHomePageService
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		private readonly IImageService _imageService;
		private readonly UserManager<TopOptionsUser> _userManager;
		public UsersHomePageService(ApplicationDbContext context, IMapper mapper, UserManager<TopOptionsUser> userManager, IImageService imageService)
		{
			_context = context;
			_mapper = mapper;
			_userManager = userManager;
			_imageService = imageService;
		}
		public async Task<UserProfileHomePageDto> GetProfile(string userId)
		{
			var user = await _context.Users.FindAsync(userId);
			return _mapper.Map<UserProfileHomePageDto>(user);
		}
		public async Task UpdateProfile(UserProfileHomePageDto dto, string userId)
		{
			var user = await _context.Users.FindAsync(userId);
			_mapper.Map(dto, user);
			await _userManager.UpdateAsync(user);
		}
		//public async Task<UserNotificationHomePageDto> GetSettings(string userId)
		//{
		//	var user = await _context.Users.FindAsync(userId);
		//	return new UserNotificationHomePageDto { SendNotification = user.SendNotification };
		//}
		//public async Task UpdateSettings(UserNotificationHomePageDto dto, string userId)
		//{
		//	var user = await _context.Users.FindAsync(userId);
		//	user.SendNotification = dto.SendNotification;
		//	await _userManager.UpdateAsync(user);
		//}
		//public async Task<StoresSettingViewModel> GetStores(bool isArabic, string userId, int? countryId)
		//{
		//	var stores = await _context.UserStores.Where(x => x.UserId == userId && x.Store.IsActive && !x.Store.IsDelete)
		//		.Select(x => new StoresViewModel
		//		{
		//			Id = x.Store.Id,
		//			Name = isArabic ? x.Store.NameAr : x.Store.NameEn,
		//			LogoPath = x.Store.LogoPath
		//		}).ToListAsync();
		//	var ids = stores.Select(x => x.Id).ToArray();
		//	var otherStores = await _context.Stores
		//		.Where(x => x.CountryStores.Any(x => x.CountryId == countryId) && !ids.Contains(x.Id) && x.IsActive && !x.IsDelete)
		//	   .Take(15).Select(x => new StoresViewModel
		//	   {
		//		   Id = x.Id,
		//		   Name = isArabic ? x.NameAr : x.NameEn,
		//		   LogoPath = x.LogoPath
		//	   }).ToListAsync();

		//	return new StoresSettingViewModel
		//	{
		//		FollowedStores = stores,
		//		OtherStores = otherStores
		//	};
		//}
		//public async Task<List<BlogAdItemVm>> GetFavorites(bool isArabic, string userId, int? countryId)
		//{
		//	return await _context.ProductFavorites.Where(x => x.Product.Store.IsActive && x.UserId == userId && x.Product.IsActive && !x.Product.IsDelete)
		//		.Select(c => new BlogAdItemVm
		//		{
		//			Id = c.ProductId,
		//			StoreLogoPath = c.Product.LogoPath ?? c.Product.Store.LogoPath,
		//			Type = c.Product.Type,
		//			StoreName = isArabic ? c.Product.Store.NameAr : c.Product.Store.NameEn,
		//			CouponText = c.Product.Type == ItemType.Product ? c.Product.Cuopon : c.Product.CouponText,
		//			Discount = c.Product.Discount,
		//			Link = c.Product.Link,
		//			LogoPath = c.Product.LogoPath,
		//			Currency = isArabic ? c.Product.CountryProducts.Any(x => x.CountryId == countryId) && c.Product.CountryProducts.FirstOrDefault(x => x.CountryId == countryId).Price.HasValue
		//					  ? c.Product.CountryProducts.FirstOrDefault(x => x.CountryId == countryId).Country.Currency.NameAr
		//					  : c.Product.Currency.NameAr
		//					  : c.Product.CountryProducts.Any(x => x.CountryId == countryId) && c.Product.CountryProducts.FirstOrDefault(x => x.CountryId == countryId).Price.HasValue
		//					  ? c.Product.CountryProducts.FirstOrDefault(x => x.CountryId == countryId).Country.Currency.NameEn
		//					  : c.Product.Currency.NameEn,
		//			Price = c.Product.Price,
		//			PremiumText = isArabic ? c.Product.PremiumTextAr : c.Product.PremiumTextEn,
		//			Tag = isArabic ? c.Product.ProductTags.FirstOrDefault(x => !x.Tag.IsDelete).Tag.NameAr : c.Product.ProductTags.FirstOrDefault(x => !x.Tag.IsDelete).Tag.NameEn,
		//			Name = isArabic ? c.Product.NameAr : c.Product.NameEn,
		//			StoreId = c.Product.StoreId
		//		}).ToListAsync();
		//}

		public async Task<bool> UploadUserImage(UploadUserImageDto dto, string userId)
		{
			var user = await _context.Users.FindAsync(userId);
			if (dto.Image != null)
			{
				var image = await _imageService.Save(dto.Image, "Images");
				user.ImagePath = image;
				await _userManager.UpdateAsync(user);
				return true;
			}
			return false;
		}
	}
}
