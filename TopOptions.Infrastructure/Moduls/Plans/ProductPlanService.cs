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
using TopOptions.Models.DTOs.Plan;
using TopOptions.Models.Entities.Plan;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Infrastructure.Moduls.Plans
{
   public class ProductPlanService : IProductPlanService
    {
		
			private readonly ApplicationDbContext _context;
			private readonly IMapper _mapper;



			public ProductPlanService(ApplicationDbContext context, IMapper mapper)
			{
				_context = context;
				_mapper = mapper;
			}
			public async Task<bool> Active(int id, string EmailUser)
			{
				var coupon = _context.ProductPlan.FirstOrDefault(x => x.Id == id);
				if (coupon == null)
					throw new OFErrorException("ItemNotFound");
				if (coupon.IsDelete)
					throw new OFErrorException("ItemDeleted");
				coupon.IsActive = !coupon.IsActive;
				coupon.UpdatedBy = EmailUser;
				coupon.UpdatedAt = DateTime.Now;
				_context.ProductPlan.Update(coupon);
				await _context.SaveChangesAsync();
				return coupon.IsActive;
			}
			public async Task<ProductPlanVm> Create(CreateProductPlanDto dto, string EmailUser)
			{
				var obj = _mapper.Map<CreateProductPlanDto, ProductPlan>(dto);
				obj.CreatedBy = EmailUser;
				obj.IsActive = true;
				obj.IsDelete = false;
			 

				_context.ProductPlan.Add(obj);
				await _context.SaveChangesAsync();
				return _mapper.Map<ProductPlan, ProductPlanVm>(obj);
			}
			public async Task<bool> Delete(int id, string EmailUser)
			{
				var coupon = _context.ProductPlan.FirstOrDefault(x => x.Id == id);
				if (coupon == null)
					throw new OFErrorException("ItemNotFound");
				if (coupon.IsDelete)
					throw new OFErrorException("ItemDeleted");
				coupon.IsDelete = true;
				coupon.UpdatedBy = EmailUser;
				coupon.UpdatedAt = DateTime.Now;
				_context.ProductPlan.Update(coupon);
				await _context.SaveChangesAsync();
				return true;
			}
			 

			public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
			{
				var currentDate = DateTime.Now.Date;
				var queryString = _context.ProductPlan.Where(x =>
			 !x.IsDelete
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Name.Contains(query.GeneralSearch) || x.PlanFeatrues1.Contains(query.GeneralSearch) || x.PlanFeatrues2.Contains(query.GeneralSearch) || x.PlanFeatrues3.Contains(query.GeneralSearch))
 			 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
			&& (!query.From.HasValue || x.CreatedAt >= query.From)
			&& (!query.To.HasValue || x.CreatedAt <= query.To));

			var dataCount = queryString.Count();
				var skipValue = pagination.GetSkipValue();
				var dataList = queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
					.Select(x => new ProductPlanVm
					{
						Id = x.Id,
						Price = x.Price,
						Period = x.Period.ToString(),
						PlanFeatrues1 = x.PlanFeatrues1,
						PlanFeatrues2 = x.PlanFeatrues2,
						PlanFeatrues3 = x.PlanFeatrues3,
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


			public async Task<UpdateProductPlanDto> Get(int id)
			{
				var obj = _context.ProductPlan.FirstOrDefault(d => d.Id == id);
				if (obj == null)
					throw new OFErrorException("ItemNotFound");
				if (obj.IsDelete)
					throw new OFErrorException("ItemDeleted");
				var res = _mapper.Map<ProductPlan, UpdateProductPlanDto>(obj);
				return res;
			}

			public async Task<ProductPlanVm> Update(UpdateProductPlanDto dto, string UserEmail)
			{
				var product = _context.ProductPlan.FirstOrDefault(x => x.Id == dto.Id);
				if (product == null)
					throw new OFErrorException("ItemNotFound");
				if (product.IsDelete)
					throw new OFErrorException("ItemDeleted");

				product.PlanFeatrues1 = dto.PlanFeatrues1;
				product.PlanFeatrues2 = dto.PlanFeatrues2;
				product.PlanFeatrues3 = dto.PlanFeatrues3;
				product.Name = dto.Name;
				product.Price = dto.Price;
				product.Period = dto.Period; 
				_context.ProductPlan.Update(product);
				await _context.SaveChangesAsync();
				return _mapper.Map<ProductPlan, ProductPlanVm>(product);
			}


			public async Task<List<BaseVm>> List()
			{
				var list = _context.ProductPlan;

				return  list.AsNoTracking().Select(x => new BaseVm
				{
					Id = x.Id,
					Name = x.Name,

				}).ToList();
			}

 
	}
}
