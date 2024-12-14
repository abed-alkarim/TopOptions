using AutoMapper;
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
		private readonly IMapper _mapper;
		private readonly IImageService _ImageService;

		
		public AnalyticsService(ApplicationDbContext context, IMapper mapper , IImageService IImageService)
		{
			_context = context;
			_mapper = mapper;
			_ImageService = IImageService;
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon =  _context.AnalyticsProduct.FirstOrDefault(x => x.Id == id);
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
			var obj = _mapper.Map<CreateAnalysisDto, Analysis>(dto);
			obj.CreatedBy = EmailUser;
			obj.CreatedAt = DateTime.Now;
			obj.IsActive = true;
			obj.IsDelete = false;

			if (dto.ImgUrl != null)
				obj.ImgUrl = await _ImageService.Save(dto.ImgUrl, "Images");

			if (dto.ImgUrl2 != null)
				obj.ImgUrl2 = await _ImageService.Save(dto.ImgUrl2, "Images");

			if (dto.ImgUrl3 != null)
				obj.ImgUrl3 = await _ImageService.Save(dto.ImgUrl3, "Images");


			_context.AnalyticsProduct.Add(obj);
			await _context.SaveChangesAsync();
			return _mapper.Map<Analysis, AnalyticsVm>(obj);
		}
		public async Task<bool> Delete(int id, string EmailUser)
		{
			var coupon =  _context.AnalyticsProduct.FirstOrDefault(x => x.Id == id);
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
			var obj =  _context.AnalyticsProduct.FirstOrDefault(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<Analysis, UpdateAnalysisDto>(obj);
			return res;
		}

		public async Task<AnalyticsVm> Details(int id)
		{
			var obj = _context.AnalyticsProduct.FirstOrDefault(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");

			var res = _mapper.Map<Analysis, AnalyticsVm>(obj);
			return res;
		}

		public async Task<AnalyticsVm> Update(UpdateAnalysisDto dto, string UserEmail)
		{
			var product = _context.AnalyticsProduct.FirstOrDefault(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.Subject = dto.Subject;
			product.Content = dto.Content;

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
			return _mapper.Map<Analysis, AnalyticsVm>(product);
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
