
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.DTOs.Contact;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Home_Page;
using TopOptions.Models.Entities;
using TopOptions.Models.Enums;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.HomePage;

namespace TopOptions.Infrastructure.Moduls.HomePage
{
	public class HomePageService : IHomePageService
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public HomePageService(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<bool> Active(int id)
		{
			var coupon = await _context.TopOptionsSPage.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("العنصر غر موجود");
			if (coupon.IsDelete)
				throw new OFErrorException("العنصر محذوف");
			coupon.IsActive = !coupon.IsActive;

			coupon.UpdatedAt = DateTime.Now;
			_context.TopOptionsSPage.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<HomePageViewModel> Create(HomePageDto dto, PageType pageType)
		{
			var obj = _mapper.Map<HomePageDto, TopOptionsSPage>(dto);
			obj.CreatedBy = "admin";
			obj.PageType = pageType;
			_context.TopOptionsSPage.Add(obj);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptionsSPage, HomePageViewModel>(obj);
		}
		public async Task<bool> Delete(int id)
		{
			var coupon = await _context.TopOptionsSPage.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsDelete = true;
			coupon.UpdatedBy = "admin";
			coupon.UpdatedAt = DateTime.Now;
			_context.TopOptionsSPage.Update(coupon);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<ResponseDto> GetAll(Pagination pagination, Query query, PageType pageType)
		{
			var queryString = _context.TopOptionsSPage;
  

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new HomePageViewModel
				{
					Id = x.Id,
					Name = x.Name,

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
		public async Task<HomePageViewModel> Get( int id, PageType PageType)
		{
			var obj = await _context.TopOptionsSPage.FirstOrDefaultAsync(d => d.Id == id && d.PageType == PageType);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<TopOptionsSPage, HomePageViewModel>(obj);
			return res;
		}
		public async Task<HomePageViewModel> Get( PageType PageType)
		{
			var obj = await _context.TopOptionsSPage.FirstOrDefaultAsync(d=>d.PageType == PageType);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<TopOptionsSPage, HomePageViewModel>(obj);
			return res;
		}
		public async Task<HomePageViewModel> Update(HomePageDto dto, PageType pageType)
		{
			var product = await _context.TopOptionsSPage.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.Name = dto.Name;

			_context.TopOptionsSPage.Update(product);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptionsSPage, HomePageViewModel>(product);
		}


		public async Task<List<BaseVm>> List(PageType pageType)
		{
			var list = _context.TopOptionsSPage.Where(d => d.PageType == pageType);

			return await list.AsNoTracking().Select(x => new BaseVm
			{
				Id = x.Id,
				Name = x.Name,

			}).ToListAsync();
		}



		public async Task AddContactMessage(ContactDto dto)
		{
			var contact = new TopOptions.Models.Entities.Contact.Contact
			{
				MessageText = dto.MessageText,
				PhoneNo = dto.PhoneNo,
				Name = dto.Name,
				Email = dto.Email,
				Title = dto.Title,
				ContactStatus = ContactStatus.Pending

			};
			_context.Contact.Add(contact);
			await _context.SaveChangesAsync();
		}


	}
}
