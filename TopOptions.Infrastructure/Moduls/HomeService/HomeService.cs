//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using TopOptions.Data;
//using TopOptions.Infrastructure.Utility;
//using TopOptions.Models.DTOs.Helpers;
//using TopOptions.Models.ViewModel.Home;

//namespace TopOptions.Infrastructure.Moduls.HomeService
//{
//	public class HomeService : IHomeService
//	{
//		private readonly ApplicationDbContext _context;
//		public HomeService(ApplicationDbContext context)
//		{
//			_context = context;
//		}

//		public async Task<List<CategoryStatisticsVm>> GetCategoryStatistics(bool isArabic, int? storeId)
//		{
//			return await _context.Categories.Where(x => !x.IsDelete && x.IsActive).Select(x => new CategoryStatisticsVm
//			{
//				Name = isArabic ? x.NameAr : x.NameEn,
//				Count = x.CategoryProducts.Count(y => !y.Product.IsDelete && y.Product.IsActive
//				&& (!storeId.HasValue || y.Product.StoreId == storeId))
//			}).OrderByDescending(x => x.Count).Take(5).ToListAsync();
//		}

//		public async Task<List<CountryStatisticsVm>> GetCountryStatistics(bool isArabic, int? storeId)
//		{
//			return await _context.Countries.Where(x => !x.IsDelete && x.IsActive)
//				.Select(x => new CountryStatisticsVm
//				{
//					Name = isArabic ? x.NameAr : x.NameEn,
//					Count = x.CountryProducts.Count(y => !y.Product.IsDelete && y.Product.IsActive
//					&& (!storeId.HasValue || y.Product.StoreId == storeId))
//				}).OrderByDescending(x => x.Count).Take(5).ToListAsync();
//		}
//		public async Task<List<LastStoreVm>> GetLastStoresStatistics(bool isArabic)
//		{
//			return await _context.Stores.Where(x => !x.IsDelete)
//				.Select(x => new LastStoreVm
//				{
//					Id = x.Id,
//					Name = isArabic ? x.NameAr : x.NameEn,
//					LogoPath = x.LogoPath,
//					Category = isArabic ? x.Category.NameAr : x.Category.NameEn,
//				}).OrderByDescending(x => x.Id).Take(5).ToListAsync();
//		}
//		public async Task<ResponseDto> GetTransStatistics(Pagination pagination, Query query)
//		{
//			var queryString = _context.PurchaseCoursePlanHistory.Where(x => !x.IsDelete
//			&& (!query.From.HasValue || x.PurchaseDate >= query.From)
//				&& (!query.To.HasValue || x.PurchaseDate <= query.To));

//			var dataCount = queryString.Count();
//			var skipValue = pagination.GetSkipValue();
//			var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
//				.Select(x => new TransStatisticsVm
//				{
//					Id = x.Id,
//					Name = IsArabic ? x.Plan.NameAr : x.Plan.NameEn,
//					StoreName = IsArabic ? x.Store.NameAr ?? "---" : x.Store.NameEn ?? "---",
//					Amount = x.Price,
//					PurchaseDate = x.PurchaseDate.ToString("MM/dd/yyyy : hh:mm tt"),
//				}).ToListAsync();
//			var pages = pagination.GetPages(dataCount);
//			return new ResponseDto
//			{
//				data = dataList,
//				meta = new Meta
//				{
//					page = pagination.Page,
//					perpage = pagination.PerPage,
//					pages = pages,
//					total = dataCount,
//				}
//			};
//		}
//		public async Task<CountStatisticsVm> GetCountStatistics()
//		{
//			return new CountStatisticsVm
//			{
//				AllUsersCount = await _context.Users.Where(x => !x.IsDelete).CountAsync(),
//				UserInCoursePlanCount = await _context.PurchaseCoursePlanHistory.Where(x => !x.IsDelete && !x.IsArchive).CountAsync(),
//				UserInProducPlanCount = await _context.PurchaseProductPlanHistory.Where(x => !x.IsDelete && !x.IsArchive).CountAsync(),
//			};
//		}
//	}
//}
