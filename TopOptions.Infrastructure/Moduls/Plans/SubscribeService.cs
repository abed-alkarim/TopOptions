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
using TopOptions.Models.Entities.Plan;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel.Plan;
using TopOptions.Models.ViewModels.Plan;

namespace TopOptions.Infrastructure.Moduls.Plans
{
   public class SubscribeService: ISubscribeService
    {
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public SubscribeService(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		public async Task<bool> IsInPlan(string userId)
        {
            var obj = await _context.PurchaseProductPlanHistory.FirstOrDefaultAsync(x => x.UserId == userId);

            if (obj == null)   
				return false;
			  
			return true;
		}
 
		public async Task<CurrentPlanVm> UserPlan(string userId)
		{
			var Plan = await _context.PurchaseProductPlanHistory.Where(d => d.UserId == userId && !d.IsArchive).Include(z => z.ProductPlan).Select(x=> new CurrentPlanVm {

				//Name = x.TopOptionsUser.UserName,
				//PlanName = x.Plan.Name,
				//PlanPeriod = x.PlanPeriod.ToString(),
				PlanPrice = x.Amount,
				DayesLeft =  GetDaysLeft(userId)

			}).FirstOrDefaultAsync(); 
			if (Plan == null)
				throw new OFErrorException("العنصر غير موجود");
			
			return Plan; 
		}

		public int  GetDaysLeft(string userId)
		{
			var Plan = _context.PurchaseProductPlanHistory.Where(d => d.UserId == userId).FirstOrDefault(); 
			if (!Plan.IsArchive && Plan.EndDate >= DateTime.Now)
			{
				TimeSpan timeSpan = (TimeSpan)(Plan.EndDate - DateTime.Now);
				return  timeSpan.Days;
			}
			else
			{
				return 0;
			}
		}

		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var queryString = _context.PurchaseProductPlanHistory
				.Where(x => (string.IsNullOrEmpty(query.GeneralSearch)));

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new SubscribeVm
				{
					Id = x.Id,
					Amount = x.Amount ,
					From = x.CreatedAt,
					//To = x.CreatedAt + DateTime.Now(2023,9,9) ,
					PlanPeriod = x.ProductPlan.Period.ToString(),
					IsArchive =x.IsArchive,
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

		//public async Task<PlanVm> Subscription(PlanViewModel dto)
		//{

		//	var obj = _mapper.Map<CurrentPlanVm, TopOptions.Models.Entities.Plan.Plan>(dto);
		//	obj.Name = dto.Plan.Name;
		//	obj.Price = dto.Plan.Price;
		//	obj.Period = dto.Plan.Period;

		//	if (dto.PlanFeatures != null)
		//	{
		//		obj.PlanFeatrues = dto.PlanFeatures.Select(pf => new PlanFeatrue
		//		{
		//			Name = pf.Name,
		//		}).ToList();
		//	}

		//	obj.IsActive = true;
		//	obj.IsDelete = false;
		//	_context.Plans.Add(obj);
		//	await _context.SaveChangesAsync();
		//	return _mapper.Map<Plan, PlanVm>(obj);
		//}


	}
}
