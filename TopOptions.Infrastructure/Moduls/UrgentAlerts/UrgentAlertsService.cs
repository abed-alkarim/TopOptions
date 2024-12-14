using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.UrgentAlerts;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.UrgentAlerts;

namespace TopOptions.Infrastructure.Moduls.UrgentAlerts
{ 
	public class UrgentAlertsService : IUrgentAlertsService
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public UrgentAlertsService(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon = await _context.UrgentAlerts.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsActive = !coupon.IsActive;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.UrgentAlerts.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<UrgentAlertVm> Create(CreateUrgentAlertDto dto, string EmailUser)
		{
			var obj = _mapper.Map<CreateUrgentAlertDto, TopOptions.Models.Entities.UrgentAlerts.UrgentAlerts>(dto);
			obj.CreatedBy = EmailUser;

			obj.IsActive = true;
			obj.IsDelete = false;
			_context.UrgentAlerts.Add(obj);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.UrgentAlerts.UrgentAlerts, UrgentAlertVm>(obj);
		}
		public async Task<bool> Delete(int id, string EmailUser)
		{
			var coupon = await _context.UrgentAlerts.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsDelete = true;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.UrgentAlerts.Update(coupon);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var queryString = _context.UrgentAlerts
				.Where(x =>
			 !x.IsDelete
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.MessageContent.Contains(query.GeneralSearch)  )

			 );

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new UrgentAlertVm
				{
					Id = x.Id,
					StartFrom = x.StartFrom,
					EndIn = x.EndIn,
					MessageContent = x.MessageContent,
					bg_Color = x.bg_Color, 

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
		public async Task<UpdateUrgentAlertDto> Get(int id)
		{
			var obj = await _context.UrgentAlerts.FirstOrDefaultAsync(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<TopOptions.Models.Entities.UrgentAlerts.UrgentAlerts, UpdateUrgentAlertDto>(obj);
			return res;
		} 
		public async Task<UrgentAlertVm> Update(UpdateUrgentAlertDto dto, string UserEmail)
		{
			var product = await _context.UrgentAlerts.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");
			product.StartFrom = dto.StartFrom;
			product.EndIn = dto.EndIn;
			product.bg_Color = dto.bg_Color;
			product.MessageContent = dto.MessageContent;
			product.UpdatedBy = UserEmail;
			_context.UrgentAlerts.Update(product);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.UrgentAlerts.UrgentAlerts, UrgentAlertVm>(product);
		} 
		public async Task<List<UrgentAlertVm>> List()
		{
			var list = _context.UrgentAlerts;

			return await list.AsNoTracking().Select(x => new UrgentAlertVm
			{
				Id = x.Id,
				StartFrom = x.StartFrom,
				//StartFrom = x.StartFrom,
				//StartFrom = x.StartFrom,
				//StartFrom = x.StartFrom,

			}).ToListAsync();
		}
	}
}
