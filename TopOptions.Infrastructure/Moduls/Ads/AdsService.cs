using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 
using TopOptions.Infrastructure.Moduls.Image;
using TOOP.Infrastructure.Utility;
using TopOptions.Data;
using TopOptions.Models.Exceptions;
using TopOptions.Models.DTOs.Ads;
using TopOptions.Models.ViewModel.TopOptions_Settings;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModel;
using TopOptions.Infrastructure.Utility;

namespace TopOptions.Infrastructure.Moduls.Ads
{
	public class AdsService : IAdsService
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		private readonly IImageService _imageService;
		public AdsService(ApplicationDbContext context, IMapper mapper, IImageService imageService /*, ITapPaymentService tapPaymentService*/)
		{
			_context = context;
			_mapper = mapper;
			_imageService = imageService;
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon = await _context.Adss.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsActive = !coupon.IsActive;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.Adss.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<AdsVm> Create(CreateAdsDto dto, string EmailUser)
		{
			var obj = _mapper.Map<CreateAdsDto, TopOptions.Models.Entities.TopOptions_Settings.Ads>(dto);
			obj.CreatedBy = EmailUser;

			obj.IsActive = true;
			obj.IsDelete = false;
			if (dto.ImgPath != null)
				obj.ImgPath = await _imageService.Save(dto.ImgPath, "Images");
			_context.Adss.Add(obj);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.TopOptions_Settings.Ads, AdsVm>(obj);
		}
		public async Task<bool> Delete(int id, string EmailUser)
		{
			var coupon = await _context.Adss.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsDelete = true;
			coupon.UpdatedBy = "Top Options Admin";
			coupon.UpdatedAt = DateTime.Now;
			_context.Adss.Update(coupon);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var queryString = _context.Adss
				.Where(x =>
			 !x.IsDelete
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Img_Description.Contains(query.GeneralSearch) || x.Img_Title.Contains(query.GeneralSearch) || x.ButtonName.Contains(query.GeneralSearch))
 			  
			 );

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new AdsVm
				{
					Id = x.Id,
					ImgTitle = x.Img_Title,
					ImgPath = x.ImgPath,
					ImgDescription = x.Img_Description,
					ButtonLink = x.ButtonLink,
					ButtonName = x.ButtonName,

					CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
					IsActive = x.IsActive,
				}).ToListAsync();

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
		public async Task<UpdateAdsDto> Get(int id)
		{
			var obj = await _context.Adss.FirstOrDefaultAsync(d=>d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<TopOptions.Models.Entities.TopOptions_Settings.Ads, UpdateAdsDto>(obj);
			return res;
		}

		public async Task<AdsVm> Update(UpdateAdsDto dto, string UserEmail)
		{
			var product = await _context.Adss.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted"); 
			product.Img_Title = dto.Img_Title;
			product.Img_Description = dto.Img_Description;
			product.ButtonName = dto.ButtonName;
			product.ButtonLink = dto.ButtonLink;
			 
			if (dto.ImgPath != null)
				product.ImgPath = await _imageService.Save(dto.ImgPath, "Images");

			_context.Adss.Update(product);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.TopOptions_Settings.Ads, AdsVm>(product);
		}


		public async Task<List<BaseVm>> List()
		{
			var list = _context.Adss;

			return await list.AsNoTracking().Select(x => new BaseVm
			{
				Id = x.Id,
				Name = x.Img_Title,

			}).ToListAsync();
		}
	}
}
