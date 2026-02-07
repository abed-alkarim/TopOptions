using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.NewRecommendationsDto;
using TopOptions.Models.Entities.NewRecommendations;
using TopOptions.Models.Enums;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Recommendation;

namespace TopOptions.Infrastructure.Moduls.Recommendations
{
   public class StrategicRecommendationService : IStrategicRecommendationService
    {
		private readonly ApplicationDbContext _context;
		public StrategicRecommendationService(ApplicationDbContext context)
		{
			_context = context;
		}
 

		public async Task<bool> Active(int id , string EmailUser)
		{
			var coupon = await _context.SCRecommendations.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsActive = !coupon.IsActive;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.SCRecommendations.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<SRVm> Create(CreateCRecommendationsDto dto, string EmailUser)
		{
			var obj = new SCRecommendations
			{
				TypeId = dto.TypeId ?? 0,
				SingleTypeId = dto.SingleTypeId,
				SymbolId = dto.SymbolId ?? 0,
				SideId = dto.SideId ?? 0,
				Date = dto.Date,
				SellingPrice = dto.SellingPrice,
				PurcherPrice = dto.PurcherPrice,
				ProfitRatio = dto.ProfitRatio,
				Notes = dto.Notes ?? "",
				Details = dto.Details ?? "",
				CreatedBy = EmailUser,
				ProductStatus = ProductStatus.Open,
				IsActive = true,
				IsDelete = false,
				ClosedBy = "",
				CreatedAt = DateTime.Now
			};
			_context.SCRecommendations.Add(obj);
			await _context.SaveChangesAsync();
			
			return new SRVm
			{
				Id = obj.Id,
				Details = obj.Details,
				SymbolId = obj.SymbolId,
				SideId = obj.SideId,
				TypeId = obj.TypeId,
				SellingPrice = obj.SellingPrice,
				ProfitRatio = obj.ProfitRatio,
				PurchasingPrice = obj.PurcherPrice,
				ProductStatus = obj.ProductStatus,
				Date = obj.Date?.ToString("dd/MM/yyyy") ?? "",
				Notes = obj.Notes ?? ""
			};
		}
        public async Task<bool> Delete(int id, string EmailUser)
        {
            var x = await _context.SCRecommendations.FirstOrDefaultAsync(x => x.Id == id);
            if (x == null)
                throw new OFErrorException("ItemNotFound");
            if (x.IsDelete)
                throw new OFErrorException("ItemDeleted");
            x.IsDelete = true;
            x.UpdatedBy = EmailUser;
            x.UpdatedAt = DateTime.Now;
            _context.SCRecommendations.Update(x);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var queryString = _context.SCRecommendations 
			.Where(x => x.ProductStatus == ProductStatus.Open && 
			 !x.IsDelete
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Notes.Contains(query.GeneralSearch) || x.Details.Contains(query.GeneralSearch))
 			 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
			 && (!query.SymbolId.HasValue || x.SymbolId == query.SymbolId)
			 && (!query.TypeId.HasValue || x.TypeId == query.TypeId)
			 && (!query.From.HasValue || x.CreatedAt >= query.From)
			 && (!query.To.HasValue || x.CreatedAt <= query.To)).Include(s=>s.Symbol).Include(s => s.Side).Include(s => s.Type).Include(s => s.SingleType);


			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList =  queryString.OrderByDescending(x => x.CreatedAt).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new SRVm
				{
					Id = x.Id,
					Details = x.Details,
					SymbolId = x.SymbolId,
					SideId = x.SideId,
					TypeId = x.TypeId,
					SellingPrice = x.SellingPrice,
					ProfitRatio = x.ProfitRatio,
					PurchasingPrice = x.PurcherPrice,
					ProductStatus =x.ProductStatus,
					CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
					IsActive = x.IsActive,
					SymbolName = x.Symbol.Name,
					TypeName = x.Type.Name,
					RecommendationName = x.SingleType.Name,
					SideName = x.Side.Name,
					Date = x.Date.Value.ToString("dd/MM/yyyy"),
					CreatedBy = _context.Users.Where(d => d.Email == x.CreatedBy).Select(d => d.FullName).FirstOrDefault() ?? "----",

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
		public async Task<ResponseDto> GetAllclosed(Pagination pagination, Query query)
		{
			var queryString = _context.SCRecommendations 
				.Where(x => x.ProductStatus == ProductStatus.closed &&
			 !x.IsDelete
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Notes.Contains(query.GeneralSearch) || x.Details.Contains(query.GeneralSearch))
 			 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
			 && (!query.SymbolId.HasValue || x.Symbols.Any(c => c.Id == query.SymbolId))
			 && (!query.TypeId.HasValue || x.Types.Any(c => c.Id == query.TypeId))
			&& (!query.From.HasValue || x.CreatedAt >= query.From)
			&& (!query.To.HasValue || x.CreatedAt <= query.To)).Include(s => s.Symbol).Include(s => s.Side).Include(s => s.Type).Include(s => s.SingleType);

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = queryString.OrderByDescending(x => x.CreatedAt).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new SRVm
				{
					Id = x.Id,
					Details = x.Details,
					SymbolId = x.SymbolId,
					SideId = x.SideId,
					TypeId = x.TypeId,
					SellingPrice = x.SellingPrice,
					ProfitRatio = x.ProfitRatio,
					PurchasingPrice = x.PurcherPrice,
					ProductStatus = x.ProductStatus,
					CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
					IsActive = x.IsActive,
					SymbolName = x.Symbol.Name,
					TypeName = x.Type.Name,
					RecommendationName = x.SingleType.Name,
					SideName = x.Side.Name,
					CreatedBy = _context.Users.Where(d => d.Email == x.CreatedBy).Select(d => d.FullName).FirstOrDefault() ?? "----",
					ClosedBy = _context.Users.Where(d => d.Email == x.ClosedBy).Select(d => d.FullName).FirstOrDefault() ?? "----",
					ClosedAt = x.ClosedAt,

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


		public async Task<UpdateCRecommendationsDto> Get(int id)
		{
			var obj = await _context.SCRecommendations
				.Include(d => d.Symbol)
				.Include(d => d.Type)
				.Include(d => d.SingleType)
				.Include(d => d.Side)
				.FirstOrDefaultAsync(d => d.Id == id);
		 
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");

			var res = new UpdateCRecommendationsDto
			{
				Id = obj.Id,
				TypeId = obj.TypeId,
				SingleTypeId = obj.SingleTypeId,
				SymbolId = obj.SymbolId,
				SideId = obj.SideId,
				Date = obj.Date ?? DateTime.Now,
				SellingPrice = obj.SellingPrice,
				PurcherPrice = obj.PurcherPrice,
				ProfitRatio = obj.ProfitRatio,
				Notes = obj.Notes,
				Details = obj.Details,
				ProductStatus = obj.ProductStatus,
				SymbolName = obj.Symbol?.Name,
				TypeName = obj.Type?.Name,
				SideName = obj.Side?.Name
			};
			
			res.SymbolDrop = await _context.Symbol.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToListAsync();
			res.SingleTypeDrop = await _context.SingleType.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToListAsync();
			res.TypeDrop = await _context.Type.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToListAsync();
			res.SideDrop = await _context.Side.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToListAsync();

			return res;
		}

		public async Task<SRVm> Update(UpdateCRecommendationsDto dto, string UserEmail)
		{
			var product = await _context.SCRecommendations.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.Details = dto.Details ?? "";
			product.Notes = dto.Notes ?? "";
			product.TypeId = dto.TypeId ?? 0;
			product.SingleTypeId = dto.SingleTypeId;
			product.SellingPrice = dto.SellingPrice;
			product.SymbolId = dto.SymbolId ?? 0;
			product.PurcherPrice = dto.PurcherPrice;
			product.ProfitRatio = dto.ProfitRatio;
			product.ProductStatus = dto.ProductStatus;
			product.SideId = dto.SideId ?? 0;
			product.UpdatedBy = UserEmail;
			product.UpdatedAt = DateTime.Now;

			_context.SCRecommendations.Update(product);
			await _context.SaveChangesAsync();
			
			return new SRVm
			{
				Id = product.Id,
				Details = product.Details,
				SymbolId = product.SymbolId,
				SideId = product.SideId,
				TypeId = product.TypeId,
				SellingPrice = product.SellingPrice,
				ProfitRatio = product.ProfitRatio,
				PurchasingPrice = product.PurcherPrice,
				ProductStatus = product.ProductStatus,
				Date = product.Date?.ToString("dd/MM/yyyy") ?? "",
				Notes = product.Notes ?? ""
			};
		}

		public async Task<SRVm> Close(UpdateCRecommendationsDto dto, string UserEmail)
		{
			var product = await _context.SCRecommendations.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted"); 
            product.ProductStatus = ProductStatus.closed;
            product.PurcherPrice = dto.PurcherPrice;


			 
				decimal netProfit = dto.PurcherPrice - product.SellingPrice;
				decimal totalCost;

				if (product.SellingPrice < 0)
				{
					totalCost = product.SellingPrice * -1;
				}
				else
				{
					totalCost = product.SellingPrice;
				}

			if (totalCost == 0)
			{
				product.ProfitRatio = 0;
			}
			else
			{
				product.ProfitRatio = (netProfit / totalCost) * 100;
			}

		product.ClosedAt = DateTime.Now;
		product.ClosedBy = UserEmail ?? "";
		product.UpdatedBy = UserEmail;
		product.UpdatedAt = DateTime.Now;
		_context.SCRecommendations.Update(product);
		await _context.SaveChangesAsync();
		
		return new SRVm
		{
			Id = product.Id,
			Details = product.Details,
			SymbolId = product.SymbolId,
			SideId = product.SideId,
			TypeId = product.TypeId,
			SellingPrice = product.SellingPrice,
			ProfitRatio = product.ProfitRatio,
			PurchasingPrice = product.PurcherPrice,
			ProductStatus = product.ProductStatus,
			Date = product.Date?.ToString("dd/MM/yyyy") ?? "",
			Notes = product.Notes ?? "",
			ClosedBy = product.ClosedBy ?? "",
			ClosedAt = product.ClosedAt
		};
		}
		 
		public async Task<List<BaseVm>> List()
		{
			var list = _context.SCRecommendations;

			return await list.AsNoTracking().Select(x => new BaseVm
			{
				Id=x.Id 

			}).ToListAsync();
		}

	}
}
