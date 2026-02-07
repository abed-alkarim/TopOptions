using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.DTOs.Analysis;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.Entities.Analysis;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Analytics;

namespace TopOptions.Infrastructure.Moduls.Analytics
{
   public class AnalyticsService : IAnalyticsService
	{
		private readonly ApplicationDbContext _context;
		private readonly IImageService _ImageService;

		
		public AnalyticsService(ApplicationDbContext context, IImageService IImageService)
		{
			_context = context;
			_ImageService = IImageService;
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon = await _context.AnalyticsProduct.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsActive = !coupon.IsActive;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.AnalyticsProduct.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<AnalyticsVm> Create(CreateAnalysisDto dto, string EmailUser)
		{
			var obj = new Analysis
			{
				Subject = dto.Subject,
				Content = dto.Content,
				Type = dto.Type,
				ImgUrlContent = dto.ImgUrlContent ?? "",
				ImgUrl2Content = dto.ImgUrl2Content ?? "",
				ImgUrl3Content = dto.ImgUrl3Content ?? "",
				CreatedBy = EmailUser,
				CreatedAt = DateTime.Now,
				IsActive = true,
				IsDelete = false
			};

			if (dto.ImgUrl != null)
				obj.ImgUrl = await _ImageService.Save(dto.ImgUrl, "Images");
			else
				obj.ImgUrl = "";

			if (dto.ImgUrl2 != null)
				obj.ImgUrl2 = await _ImageService.Save(dto.ImgUrl2, "Images");
			else
				obj.ImgUrl2 = "";

			if (dto.ImgUrl3 != null)
				obj.ImgUrl3 = await _ImageService.Save(dto.ImgUrl3, "Images");
			else
				obj.ImgUrl3 = "";

			_context.AnalyticsProduct.Add(obj);
			await _context.SaveChangesAsync();
			
			return new AnalyticsVm
			{
				Id = obj.Id,
				Subject = obj.Subject,
				Content = obj.Content,
				Type = obj.Type,
				ImgUrl = obj.ImgUrl,
				ImgUrl2 = obj.ImgUrl2,
				ImgUrl3 = obj.ImgUrl3,
				ImgUrlContent = obj.ImgUrlContent,
				ImgUrl2Content = obj.ImgUrl2Content,
				ImgUrl3Content = obj.ImgUrl3Content
			};
		}
		public async Task<bool> Delete(int id, string EmailUser)
		{
			var coupon = await _context.AnalyticsProduct.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsDelete = true;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.AnalyticsProduct.Update(coupon);
			await _context.SaveChangesAsync();
			return true;
		}
		//public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		//{
		//	var queryString = _context.Analysis
		//		.Where(x => (string.IsNullOrEmpty(query.GeneralSearch) || x.Subject.Contains(query.GeneralSearch)));

		//	var dataCount = queryString.Count();
		//	var skipValue = pagination.GetSkipValue();

		//	var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
		//		.Select(x => new AnalyticsVm
		//		{
		//			Id = x.Id,
		//			Subject = x.Subject,
		//			Content = x.Content,
		//			Type =x. Type,
		//			CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
		//			IsActive = x.IsActive,
		//		}).ToListAsync();

		//	var pages = pagination.GetPages(dataCount);
		//	return new ResponseDto
		//	{
		//		data = dataList,
		//		meta = new Meta
		//		{
		//			page = pagination.Page,
		//			perpage = pagination.PerPage,
		//			pages = pages,
		//			total = dataCount,
		//		}
		//	};
		//}


		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var currentDate = DateTime.Now.Date;
			var queryString = _context.AnalyticsProduct
				.Where(x =>
			 !x.IsDelete 
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Content.Contains(query.GeneralSearch) || x.Subject.Contains(query.GeneralSearch) || x.Type.Contains(query.GeneralSearch))
 			 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
			&& (!query.From.HasValue || x.CreatedAt >= query.From)
			&& (!query.To.HasValue || x.CreatedAt <= query.To));

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();
			var dataList =  queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new AnalyticsVm
				{
					Id = x.Id,
					Subject = x.Subject,
					Content = x.Content,
					Type =x.Type,
					CreatedAt = x.CreatedAt.Value.ToString("mm/dd/yyyy"),
					IsActive = x.IsActive,
					ImgUrl = x.ImgUrl,
					ImgUrl2 =x.ImgUrl2,
					ImgUrl3 =x.ImgUrl3,
					ImgUrl2Content =x.ImgUrl2Content,
					ImgUrl3Content =x.ImgUrl3Content,
					ImgUrlContent =x.ImgUrlContent


				}).ToList();
			var pages = pagination.GetPages(dataCount);
			return new ResponseDto
			{
				data = dataList,
				meta = new Meta
				{
					page = pagination.Page,
					perpage = pagination.PerPage,
					pages = pages,
					total = dataCount,
				}
			};
		}

 
		public async Task<UpdateAnalysisDto> Get(int id)
		{
			var obj = await _context.AnalyticsProduct.FirstOrDefaultAsync(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			
			return new UpdateAnalysisDto
			{
				Id = obj.Id,
				Subject = obj.Subject,
				Content = obj.Content,
				Type = obj.Type,
				ImgUrlContent = obj.ImgUrlContent,
				ImgUrl2Content = obj.ImgUrl2Content,
				ImgUrl3Content = obj.ImgUrl3Content
			};
		}

		public async Task<AnalyticsVm> Details(int id)
		{
			var obj = await _context.AnalyticsProduct.FirstOrDefaultAsync(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");

			return new AnalyticsVm
			{
				Id = obj.Id,
				Subject = obj.Subject,
				Content = obj.Content,
				Type = obj.Type,
				ImgUrl = obj.ImgUrl,
				ImgUrl2 = obj.ImgUrl2,
				ImgUrl3 = obj.ImgUrl3,
				ImgUrlContent = obj.ImgUrlContent,
				ImgUrl2Content = obj.ImgUrl2Content,
				ImgUrl3Content = obj.ImgUrl3Content
			};
		}

		public async Task<AnalyticsVm> Update(UpdateAnalysisDto dto, string UserEmail)
		{
			var product = await _context.AnalyticsProduct.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.Subject = dto.Subject;
			product.Content = dto.Content;
			product.Type = dto.Type;
			product.ImgUrlContent = dto.ImgUrlContent ?? "";
			product.ImgUrl2Content = dto.ImgUrl2Content ?? "";
			product.ImgUrl3Content = dto.ImgUrl3Content ?? "";

			if (dto.ImgUrl != null)
				product.ImgUrl = await _ImageService.Save(dto.ImgUrl, "Images");

			if (dto.ImgUrl2 != null)
				product.ImgUrl2 = await _ImageService.Save(dto.ImgUrl2, "Images");

			if (dto.ImgUrl3 != null)
				product.ImgUrl3 = await _ImageService.Save(dto.ImgUrl3, "Images");

			product.UpdatedAt = DateTime.Now;
			product.UpdatedBy = UserEmail;

			_context.AnalyticsProduct.Update(product);
			await _context.SaveChangesAsync();
			
			return new AnalyticsVm
			{
				Id = product.Id,
				Subject = product.Subject,
				Content = product.Content,
				Type = product.Type,
				ImgUrl = product.ImgUrl,
				ImgUrl2 = product.ImgUrl2,
				ImgUrl3 = product.ImgUrl3,
				ImgUrlContent = product.ImgUrlContent,
				ImgUrl2Content = product.ImgUrl2Content,
				ImgUrl3Content = product.ImgUrl3Content
			};
		}


		public async Task<List<BaseVm>> List()
		{
			var list = _context.AnalyticsProduct;

			return await list.AsNoTracking().Select(x => new BaseVm
			{
				Id = x.Id,
				Name = x.Subject,

			}).ToListAsync();
		}


	}
}
