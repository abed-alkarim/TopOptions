

//using AutoMapper;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using TopOptions.Data;
//using TopOptions.Infrastructure.Moduls.Image;
//using TOOP.Infrastructure.Utility;
//using TopOptions.Models.DTOs.Helpers;
//using TopOptions.Models.DTOs.Plan;
//using TopOptions.Models.Entities.Plan;
//using TopOptions.Models.Enums;
//using TopOptions.Models.Exceptions;
//using TopOptions.Models.ViewModel;
//using TopOptions.Models.ViewModel.Plan;
//using TopOptions.Models.ViewModels.Plan;
//using TopOptions.Infrastructure.Utility;

//namespace TopOptions.Infrastructure.Moduls.Plans
//{
//	public class PlanService : IPlanService
//	{
//		private readonly ApplicationDbContext _context;
//		private readonly IMapper _mapper;  
//		public PlanService(ApplicationDbContext context, IMapper mapper )
//		{
//			_context = context;
//			_mapper = mapper;  
//		}
//		public async Task<bool> Active(int id, string userId)
//		{
//			var coupon = await _context.Plans.FirstOrDefaultAsync(x => x.Id == id);
//			if (coupon == null)
//				throw new OFErrorException("ItemNotFound");
//			if (coupon.IsDelete)
//				throw new OFErrorException("ItemDeleted");
//			coupon.IsActive = !coupon.IsActive;
//			coupon.UpdatedBy = userId;
//			coupon.UpdatedAt = DateTime.Now;
//			_context.Plans.Update(coupon);
//			await _context.SaveChangesAsync();
//			return coupon.IsActive;
//		}
//		public async Task<PlanVm> Create(PlanViewModel dto)
//		{

//			var obj = _mapper.Map<PlanViewModel, TopOptions.Models.Entities.Plan.Plan>(dto);
//			obj.Name = dto.Plan.Name;
//			obj.Price = dto.Plan.Price;
//			obj.Period = dto.Plan.Period;

//			if (dto.PlanFeatures != null)
//			{
//				obj.PlanFeatrues = dto.PlanFeatures.Select(pf => new PlanFeatrue
//				{
//					Name = pf.Name,
//				}).ToList();
//			}

//			obj.IsActive = true;
//			obj.IsDelete = false;
//			_context.Plans.Add(obj);
//			await _context.SaveChangesAsync();
//			return _mapper.Map<Plan, PlanVm>(obj); 
//		}


	 
//		public async Task<bool> Delete(int id, string userId)
//		{
//			var coupon = await _context.Plans.FirstOrDefaultAsync(x => x.Id == id);
//			if (coupon == null)
//				throw new OFErrorException("ItemNotFound");
//			if (coupon.IsDelete)
//				throw new OFErrorException("ItemDeleted");
//			coupon.IsDelete = true; 
//			coupon.UpdatedAt = DateTime.Now;
//			_context.Plans.Update(coupon);
//			await _context.SaveChangesAsync();
//			return true;
//		}
//		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
//		{
//			var queryString = _context.Plans
//				.Where(x => (string.IsNullOrEmpty(query.GeneralSearch) || x.Name.Contains(query.GeneralSearch) ) && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive)));

//			var dataCount = queryString.Count();
//			var skipValue = pagination.GetSkipValue();

//			var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
//				.Select(x => new PlanVm
//				{
//					Id = x.Id,
//					Price = x.Price != 0 ? x.Price.ToString() : "Free", 
//					Name = x.Name ,
//					Period = x.Period,
//					CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
//					IsActive = x.IsActive,
//					PlanFeatures = x.PlanFeatrues,
// 				}).ToListAsync();

//			var pages = pagination.GetPages(dataCount);
//			return new ResponseDto
//			{
//				data = dataList,
//				meta = new Meta
//				{
//					page = pagination.Page,
//					perpage = pagination.PerPage,
//					pages = pages,
//					total = dataCount,
//				}
//			};
//		}
//		public async Task<PlanViewModel> Get(int id)
//		{
//			var Plan = await _context.Plans.Where(d=>d.Id == id).Include(z => z.PlanFeatrues).FirstOrDefaultAsync();
//			if (Plan == null)
//				throw new OFErrorException("العنصر غير موجود");
//			if (Plan.IsDelete)
//				throw new OFErrorException("العنصر محذوف");
//			var res = _mapper.Map<Plan, PlanViewModel>(Plan);
//			return res; 
 
//		}
	  
//		public async Task<PlanVm> Update( PlanViewModel dto)
//		{
//			var plan = await _context.Plans.Include(p => p.PlanFeatrues).FirstOrDefaultAsync(p => p.Id == dto.Plan.Id);
			 

//			// Update plan properties
//			plan.Name = dto.Plan.Name;
//			plan.Period = dto.Plan.Period;
//			plan.Price = dto.Plan.Price;
//			plan.IsActive = dto.Plan.IsActive;
//			plan.IsDelete = dto.Plan.IsDelete;

//			// Update plan features
//			var existingFeatures = plan.PlanFeatrues.ToDictionary(f => f.Id);
//			foreach (var featureDto in dto.PlanFeatures)
//			{
//				if (existingFeatures.TryGetValue(featureDto.Id, out var feature))
//				{
//					// Update existing feature
//					feature.Name = featureDto.Name;
//					existingFeatures.Remove(featureDto.Id);
//				}
//				else
//				{
//					// Add new feature
//					plan.PlanFeatrues.Add(new PlanFeatrue
//					{
//						Name = featureDto.Name,
//						PlanId = dto.Plan.Id
//					});
//				}
//			}

//			// Remove deleted features
//			foreach (var feature in existingFeatures.Values)
//			{
//				_context.PlanFeatrues.Remove(feature);
//			}

//			await _context.SaveChangesAsync();
//			return _mapper.Map<Plan, PlanVm>(plan);
//		}


//		public async Task<List<BaseVm>> List()
//		{
//			var list = _context.Plans;

//			return await list.AsNoTracking().Select(x => new BaseVm
//			{
//				Id = x.Id,
//				Name =  x.Name, 
//			}).ToListAsync();
//		}
 
//		public async Task<List<PlanDto>> GetActivatedPlans()
//		{

//			var plans = _context.Plans.Include(x => x.PlanFeatrues);

//			var queryString = await plans.OrderByDescending(x => x.Id).ToListAsync();
//			var res = new List<PlanDto>();
			 
//			foreach (var plan in queryString)
//			{
//				var PlanDto = new PlanDto();
//				PlanDto.Name = plan.Name;
//				PlanDto.Id = plan.Id;
//				PlanDto.Price = plan.Price;
//				PlanDto.Period = plan.Period;
//				PlanDto.Features = new List<string>();

//                foreach (var feature in plan.PlanFeatrues)
//                {
//                    string name = "";
//                    if (feature != null)
//                    {
//                        name = feature.Name;
//                    }
//                    else
//                    {
//                        if (feature != null)
//                            name = string.Format(feature.Key, feature.Count);

//                    }
//                    if (!string.IsNullOrEmpty(name))
//                        PlanDto.Features.Add(name);
//                }
//                res.Add(PlanDto);
//			}

//			return res;
//		}
//		private string HandlePeriodName(PlanPeriod period)
//		{
//			switch (period)
//			{
//				case PlanPeriod.Weekly:
//					return "Weekly";
//				case PlanPeriod.Monthly:
//					return "Monthly";
//				case PlanPeriod.Yearly:
//					return "Yearly";
//				default:
//					return "";
//			}
//		}


//		//public async Task<string> Purchase(int planId, int storeId, string userId, bool isArabic, string url)
//		//{
//		//	return await _tapPaymentService.CreateTapUrlPayment(planId, storeId, userId, isArabic, url);
//		//}
//		//public async Task CheckPayment(ResponseChargeApi dto)
//		//{
//		//	await _tapPaymentService.CheckPayment(dto);
//		//}

//		//public async Task<CurrentPlanVm> GetCurrentPlan()
//		//{
			 
// 	//		var plan = await _context.Plans.FindAsync();
//		//	var dayes = "♾️";
//		//	if (history.EndDate.HasValue)
//		//	{
//		//		dayes = Math.Round((history.EndDate.Value - DateTime.Now).TotalDays).ToString();
//		//	}
//		//	return new CurrentPlanVm
//		//	{
//		//		Name = plan.NameEn,
//		//		Description = "Here you can see how many days are left on your subscription to Hasila _BR_ and upgrade your plan as well.",
//		//		DayesLeft = dayes + "/ Left"
//		//	};
//		//}

//		//public async Task<ResponseDto> History(Pagination pagination, Query query)
//		//{
		  

//		//	var dataCount = queryString.Count();
//		//	var skipValue = pagination.GetSkipValue();

//		//	var dataList = await queryString.Skip(skipValue).Take(pagination.PerPage)
//		//		.Select(x => new HistoryPlanVm
//		//		{
//		//			Price = x.Price != 0 ? x.Price.ToString() : "Free",
//		//			Name =  x.Plan.Name,
//		//			EndDate = x.HasUnlimitedPlan ? "♾️" : x.EndDate.Value.ToString("dd/MM/yyyy"),
//		//			StartDate = x.StartDate.ToString("dd/MM/yyyy"),
//		//			HasUnlimitedPlan = x.HasUnlimitedPlan,
//		//			PurchaseDate = x.PurchaseDate.ToString("dd/MM/yyyy"),
//		//		}).ToListAsync();

//		//	var pages = pagination.GetPages(dataCount);
//		//	return new ResponseDto
//		//	{
//		//		data = dataList,
//		//		meta = new Meta
//		//		{
//		//			page = pagination.Page,
//		//			perpage = pagination.PerPage,
//		//			pages = pages,
//		//			total = dataCount,
//		//		}
//		//	};
//		//}

//		//public async Task AutoPlanHandle()
//		//{
//		//	var stores = await _context.Stores
//		//		.Include(x => x.Plan)
//		//		.Include(x => x.PurchasePlanHistories)
//		//		.Where(x => x.PlanId.HasValue && x.StoreType == StoreType.Subscriber)
//		//		.ToListAsync();

//		//	foreach (var store in stores)
//		//	{
//		//		if (store.Plan.Period != PlanPeriod.Unlimited && store.PlanEndDate.HasValue && store.PlanEndDate.Value.Date < DateTime.Now.Date)
//		//		{
//		//			var lastPlan = store.PurchasePlanHistories.OrderByDescending(c => c.StartDate)
//		//				.Where(x => (x.EndDate.HasValue && x.EndDate.Value.Date >= DateTime.Now.Date)
//		//				|| x.HasUnlimitedPlan).FirstOrDefault();
					
//		//			if (lastPlan == null) store.PlanId = null;
//		//			else
//		//			{
//		//				store.PlanId = lastPlan.PlanId;
//		//				store.PlanStartDate = lastPlan.StartDate;
//		//				store.PlanEndDate = lastPlan.EndDate;
//		//			}
//		//			_context.Stores.Update(store);
//		//		}
//		//	}
//		//	await _context.SaveChangesAsync();
//		//}
//	}
//}
