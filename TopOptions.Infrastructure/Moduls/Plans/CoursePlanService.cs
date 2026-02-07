using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Plan;
using TopOptions.Models.Entities.Plan;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Infrastructure.Moduls.Plans
{
   public class CoursePlanService : ICoursePlanService
    {
		private readonly ApplicationDbContext _context;

		public CoursePlanService(ApplicationDbContext context)
		{
			_context = context;
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon = await _context.CoursePlan.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsActive = !coupon.IsActive;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.CoursePlan.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<CoursePlanVm> Create(CreateCoursePlanDto dto, string EmailUser)
		{
			var obj = new CoursePlan
			{
				Name = dto.Name,
				Price = dto.Price,
				Duration = dto.Duration,
				Description = dto.Description ?? "",
				CreatedBy = EmailUser,
				CreatedAt = DateTime.Now,
				IsActive = true,
				IsDelete = false
			};

			_context.CoursePlan.Add(obj);
			await _context.SaveChangesAsync();
			
			return new CoursePlanVm
			{
				Id = obj.Id,
				Name = obj.Name,
				Price = obj.Price,
				Duration = obj.Duration
			};
		}
		public async Task<bool> Delete(int id, string EmailUser)
		{
			var coupon = await _context.CoursePlan.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsDelete = true;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.CoursePlan.Update(coupon);
			await _context.SaveChangesAsync();
			return true;
		}


		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var currentDate = DateTime.Now.Date;
			var queryString = _context.CoursePlan
			 .Where(x =>
			 !x.IsDelete
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Name.Contains(query.GeneralSearch) || x.Description.Contains(query.GeneralSearch))
 			 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
			&& (!query.From.HasValue || x.CreatedAt >= query.From)
			&& (!query.To.HasValue || x.CreatedAt <= query.To));


			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();
			var dataList = queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new CoursePlanVm
				{
					Id = x.Id,
					Price = x.Price,
					Duration =x.Duration,
					Name = x.Name,
					CreatedAt = x.CreatedAt.Value.ToString("mm/dd/yyyy"),
					IsActive = x.IsActive,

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


		public async Task<UpdateCoursePlanDto> Get(int id)
		{
			var obj = await _context.CoursePlan.FirstOrDefaultAsync(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			
			return new UpdateCoursePlanDto
			{
				Id = obj.Id,
				Name = obj.Name,
				Price = obj.Price,
				Duration = obj.Duration,
				Description = obj.Description
			};
		}

		public async Task<CoursePlanVm> Update(UpdateCoursePlanDto dto, string UserEmail)
		{
			var product = await _context.CoursePlan.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.Name = dto.Name;
			product.Price = dto.Price;
			product.Duration = dto.Duration;
			product.Description = dto.Description ?? "";
			product.UpdatedBy = UserEmail;
			product.UpdatedAt = DateTime.Now;
			_context.CoursePlan.Update(product);
			await _context.SaveChangesAsync();
			
			return new CoursePlanVm
			{
				Id = product.Id,
				Name = product.Name,
				Price = product.Price,
				Duration = product.Duration
			};
		}


		public async Task<List<BaseVm>> List()
		{
			var list = _context.CoursePlan;

			return await list.AsNoTracking().Select(x => new BaseVm
			{
				Id = x.Id,
				Name = x.Name,

			}).ToListAsync();
		}

	}
}
