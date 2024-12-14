using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;  
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.HttpRequests;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Infrastructure.Moduls.TapPayments;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModels.Plan;

namespace TopOptions.Infrastructure.Moduls.Payment
{
    public class PaymentService : IPaymentService
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		private readonly IImageService _imageService;
		private readonly ITapPaymentService _tapPaymentService;
		public PaymentService(ApplicationDbContext context, IMapper mapper, IImageService imageService, ITapPaymentService tapPaymentService)
		{
			_context = context;
			_mapper = mapper;
			_imageService = imageService;
			_tapPaymentService = tapPaymentService;
		}
		public async Task<string> PurchaseCoursePlan(int planId, string userId,  string url)
		{
			return await _tapPaymentService.CreateTapUrlCoursePayment(planId, userId,  url);
		}

		public async Task<string> PurchaseProductPlan(int planId, string userId, string url)
		{
			return await _tapPaymentService.CreateTapUrlPrdouctPayment(planId, userId, url);
		}

		public async Task<string> RenewalProductPlan(int planId, string userId, string url)
		{
			return await _tapPaymentService.CreateTapUrlPrdouctPayment(planId, userId, url);
		}


		public async Task CheckProductPayment(ResponseChargeApi dto)
		{
			await _tapPaymentService.CheckProductPayment(dto);
		}
		public async Task CheckCoursePayment(ResponseChargeApi dto)
		{
			await _tapPaymentService.CheckCoursePayment(dto);
		}


		public async Task<CurrentPlanVm> GetCurrentPlan(string? UserId)
		{
            var user = await _context.Users.FindAsync(UserId); 
            var history =  _context.PurchaseProductPlanHistory.FirstOrDefault(x => x.UserId == UserId);
            var planId =  _context.PurchaseProductPlanHistory.Where(x => x.UserId == UserId).Select(d=>d.ProductPlanId).FirstOrDefault();
            var plan =  _context.ProductPlan.Find(planId);
            var dayes = "";
            if (history.EndDate.HasValue)
            {
                dayes = Math.Round((history.EndDate.Value - DateTime.Now).TotalDays).ToString();
            }
            return new CurrentPlanVm
            {
                Name = plan.Name,
                PlanName = plan.Name,
                PlanPrice = plan.Price,
                PlanPeriod = plan.PlanFeatrues1,
                DayLeft = dayes + "/",
				Amount = history.Amount
			};

			
		}

		public async Task<CurrentPlanVm> GetCoursePlan(string? UserId)
		{
			var user = await _context.Users.FindAsync(UserId);
			var history = _context.PurchaseCoursePlanHistory.FirstOrDefault(x => x.UserId == user.Id);
			var planId = _context.PurchaseCoursePlanHistory.Where(x => x.UserId == user.Id).Select(d => d.CoursePlanId).FirstOrDefault();
			var plan = _context.CoursePlan.Find(planId);
			var dayes = "";
			if (history.EndDate.HasValue)
			{
				dayes = Math.Round((history.EndDate.Value - DateTime.Now).TotalDays).ToString();
			}
			return new CurrentPlanVm
			{
				Name = plan.Name,
				PlanName = plan.Name,
				PlanPrice = plan.Price,
				PlanDescription = plan.Description,
				DayLeft = dayes,
				Amount = history.Amount


			};

		 
		}


		public async Task<ResponseDto> CourseHistory(Pagination pagination, Query query,  string? userid)
		{
			var queryString = _context.PurchaseCoursePlanHistory.Include(d=>d.CoursePlan)
							.Where(x => x.UserId == userid);

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = await queryString.Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new HistoryPlanVm
				{
					Price =  x.Amount.ToString() ,
					UserName =   _context.Users.Where(d=>d.Id == x.UserId).Select(d=>d.UserName).FirstOrDefault(),
					Name =  x.CoursePlan.Name,
					PurchaseDate = x.PurchaseDate.Value.ToString("dd/MM/yyyy"),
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

		public async Task<ResponseDto> ProductHistory(Pagination pagination, Query query, string? userid)
		{
			var queryString = _context.PurchaseProductPlanHistory.Include(d => d.ProductPlan)
							.Where(x => x.UserId == userid);

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = await queryString.Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new HistoryPlanVm
				{
					Price = x.Amount.ToString(),
					UserName = _context.Users.Where(d => d.Id == x.UserId).Select(d => d.UserName).FirstOrDefault(),
					Name = x.ProductPlan.Name,
					EndDate = x.EndDate.Value.ToString("dd/MM/yyyy"),
					StartDate = x.StartDate.Value.ToString("dd/MM/yyyy"),
					PurchaseDate = x.PurchaseDate.Value.ToString("dd/MM/yyyy"),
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



	}
}
