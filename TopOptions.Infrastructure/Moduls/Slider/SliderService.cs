using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Image;
using TOOP.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Slider;
using TopOptions.Models.Entities;
using TopOptions.Models.Entities.TopOptions_Settings;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.TopOptions_Settings;
using TopOptions.Infrastructure.Utility;

namespace TopOptions.Infrastructure.Moduls.Slider
{
   public class SliderService: ISliderService
    {
      
        private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		private readonly IImageService _imageService; 
		public SliderService(ApplicationDbContext context, IMapper mapper, IImageService imageService /*, ITapPaymentService tapPaymentService*/)
		{
			_context = context;
			_mapper = mapper;
			_imageService = imageService; 
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon = await _context.Sliders.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsActive = !coupon.IsActive;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.Sliders.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<SliderVm> Create(CreateSliderDto dto, string EmailUser)
		{
			var obj = _mapper.Map<CreateSliderDto, TopOptions.Models.Entities.TopOptions_Settings.Slider>(dto);
			obj.CreatedBy = EmailUser;
			if (dto.ImgPath != null)
				obj.ImgPath = await _imageService.Save(dto.ImgPath, "Images"); 
			_context.Sliders.Add(obj);
			await _context.SaveChangesAsync(); 
			return _mapper.Map<TopOptions.Models.Entities.TopOptions_Settings.Slider, SliderVm>(obj);
		}
		public async Task<bool> Delete(int id, string EmailUser)
		{
			var coupon = await _context.Sliders.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsDelete = true;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.Sliders.Update(coupon);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var queryString = _context.Sliders
				.Where(x =>  (string.IsNullOrEmpty(query.GeneralSearch) || x.Img_Title.Contains(query.GeneralSearch)));

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new SliderVm
				{
					Id = x.Id,
					ImgTitle = x.Img_Title ,
					ImgPath = x.ImgPath , 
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
		public async Task<UpdateSliderDto> Get(int id)
		{
			var obj = await _context.Sliders.FirstOrDefaultAsync(d=>d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<TopOptions.Models.Entities.TopOptions_Settings.Slider, UpdateSliderDto>(obj);
			return res;
		}

		public async Task<SliderVm> Update(UpdateSliderDto dto, string UserEmail)
		{
			var product = await _context.Sliders.FirstOrDefaultAsync(x=> x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.Img_Title = dto.Img_Title; 
			product.Img_Description = dto.Img_Description;
			product.ButtonName = dto.ButtonName;
			product.ButtonLink = dto.ButtonLink;


			product.UpdatedBy = UserEmail;

			if (dto.ImgPath != null)
				product.ImgPath = await _imageService.Save(dto.ImgPath, "Images");


			_context.Sliders.Update(product);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.TopOptions_Settings.Slider, SliderVm>(product);
		}

		 
		public async Task<List<BaseVm>> List()
		{
			var list = _context.Sliders;

			return await list.AsNoTracking().Select(x => new BaseVm
			{
				Id = x.Id,
				Name = x.Img_Title,
				 
			}).ToListAsync();
		}

	}
}
