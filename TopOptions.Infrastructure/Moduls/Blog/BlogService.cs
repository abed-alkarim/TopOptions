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
using TopOptions.Models.DTOs.Blog;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Blog;

namespace TopOptions.Infrastructure.Moduls.Blog
{
   public class BlogService : IBlogService
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		private readonly IImageService _ImageService;

		
		public BlogService(ApplicationDbContext context, IMapper mapper , IImageService IImageService)
		{
			_context = context;
			_mapper = mapper;
			_ImageService = IImageService;
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon =  _context.Blog.FirstOrDefault(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsActive = !coupon.IsActive;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.Blog.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<BlogVm> Create(CreateBlogDto dto, string EmailUser)
		{
			var obj = _mapper.Map<CreateBlogDto, TopOptions.Models.Entities.Blog.Blog>(dto);
			obj.CreatedBy = EmailUser;
			obj.IsActive = true;
			obj.IsDelete = false; 
			if (dto.ImgUrl != null)
				obj.ImgUrl = await _ImageService.Save(dto.ImgUrl, "Images"); 

			_context.Blog.Add(obj);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.Blog.Blog, BlogVm>(obj);
		}
		public async Task<bool> Delete(int id, string EmailUser)
		{
			var coupon =  _context.Blog.FirstOrDefault(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsDelete = true;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.Blog.Update(coupon);
			await _context.SaveChangesAsync();
			return true;
		}
		 
		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var currentDate = DateTime.Now.Date;
			var queryString = _context.Blog
				.Where(x =>
			 !x.IsDelete 
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Content.Contains(query.GeneralSearch) || x.Title.Contains(query.GeneralSearch) || x.CategoryName.Contains(query.GeneralSearch))
 			 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
			&& (!query.From.HasValue || x.CreatedAt >= query.From)
			&& (!query.To.HasValue || x.CreatedAt <= query.To));

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();
			var dataList =  queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new BlogVm
				{
					Id = x.Id,
					Title = x.Title,
					Content = x.Content,
					CategoryName =x.CategoryName,
					CreatedAt = x.CreatedAt.Value.ToString("mm/dd/yyyy"),
					IsActive = x.IsActive,
					ImgUrl = x.ImgUrl, 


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

 
		public async Task<UpdateBlogDto> Get(int id)
		{
			var obj =  _context.Blog.FirstOrDefault(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<TopOptions.Models.Entities.Blog.Blog, UpdateBlogDto>(obj);
			return res;
		}

		public async Task<BlogVm> GetRecord(int id)
		{
			var obj = _context.Blog.FirstOrDefault(d => d.Id == id);


			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<TopOptions.Models.Entities.Blog.Blog, BlogVm>(obj);
			return res;
		}


		
		public async Task<BlogVm> Update(UpdateBlogDto dto, string UserEmail)
		{
			var product = _context.Blog.FirstOrDefault(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.Title = dto.Title;
			product.Content = dto.Content;
			product.CategoryName = dto.CategoryName;
			product.Url = dto.Url;

			if (dto.ImgUrl != null)
				product.ImgUrl = await _ImageService.Save(dto.ImgUrl, "Images");

		 




			_context.Blog.Update(product);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.Blog.Blog, BlogVm>(product);
		}


		public async Task<List<BaseVm>> List()
		{
			var list = _context.Blog;

			return await list.AsNoTracking().Select(x => new BaseVm
			{
				Id = x.Id,
				Name = x.Title,

			}).ToListAsync();
		}


	}
}
