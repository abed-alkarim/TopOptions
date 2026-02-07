using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Stock;
using TopOptions.Models.Entities.Stock;
using TopOptions.Models.Enums;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Stock;

namespace TopOptions.Infrastructure.Moduls.Stock
{
  public  class StockService : IStockService
    {
		private readonly ApplicationDbContext _context;
		
		public StockService(ApplicationDbContext context)
		{
			_context = context;
		}


		public async Task<StockVm> Close(UpdateStockDto dto, string UserEmail)
		{
			var product = await _context.Stock.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.ProductStatus = ProductStatus.closed;
			product.PurcherPrice = dto.PurcherPrice;

			decimal profit = dto.PurcherPrice - product.SellingPrice;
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
				product.ProfitRatio = (profit / totalCost) * 100;
			}

			product.ClosedAt = DateTime.Now;
			product.ClosedBy = UserEmail;
			product.UpdatedBy = UserEmail;
			product.UpdatedAt = DateTime.Now;
			_context.Stock.Update(product);
			await _context.SaveChangesAsync();
			
			return new StockVm
			{
				Id = product.Id,
				SymbolId = product.SymbolId,
				Content = product.Content,
				SellingPrice = product.SellingPrice,
				PurcherPrice = product.PurcherPrice,
				ProfitRatio = product.ProfitRatio,
				ProductStatus = product.ProductStatus,
				ClosedBy = product.ClosedBy ?? "",
				ClosedAt = product.ClosedAt
			};
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon = await _context.Stock.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsActive = !coupon.IsActive;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.Stock.Update(coupon);
			await _context.SaveChangesAsync();
			return coupon.IsActive;
		}
		public async Task<StockVm> Create(CreateStockDto dto, string EmailUser)
		{
			var obj = new Models.Entities.Stock.Stock
            {
				SymbolId = dto.SymbolId ?? 0,
				Content = dto.Content,
				SellingPrice = dto.SellingPrice,
				PurcherPrice = dto.PurcherPrice,
				ProfitRatio = dto.ProfitRatio,
				CreatedBy = EmailUser,
				CreatedAt = DateTime.Now,
				IsActive = true,
				IsDelete = false,
				ProductStatus = ProductStatus.Open,
				ClosedBy = ""
			};

			_context.Stock.Add(obj);
			await _context.SaveChangesAsync();
			
			return new StockVm
			{
				Id = obj.Id,
				SymbolId = obj.SymbolId,
				Content = obj.Content,
				SellingPrice = obj.SellingPrice,
				PurcherPrice = obj.PurcherPrice,
				ProfitRatio = obj.ProfitRatio,
				ProductStatus = obj.ProductStatus
			};
		}
		public async  Task<bool> Delete(int id, string EmailUser)
		{
			var coupon = await _context.Stock.FirstOrDefaultAsync(x => x.Id == id);
			if (coupon == null)
				throw new OFErrorException("ItemNotFound");
			if (coupon.IsDelete)
				throw new OFErrorException("ItemDeleted");
			coupon.IsDelete = true;
			coupon.UpdatedBy = EmailUser;
			coupon.UpdatedAt = DateTime.Now;
			_context.Stock.Update(coupon);
			await _context.SaveChangesAsync();
			return true;
		}
		public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
		{
			var queryString = _context.Stock
             .Where(x => x.ProductStatus == ProductStatus.Open &&
			 !x.IsDelete
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Content.Contains(query.GeneralSearch) )
 			 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
			  && (!query.SymbolId.HasValue || x.SymbolId == query.SymbolId)
			&& (!query.From.HasValue || x.CreatedAt >= query.From)
			&& (!query.To.HasValue || x.CreatedAt <= query.To)).Include(s => s.Symbol);
			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList =  queryString.OrderByDescending(x => x.CreatedAt).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new StockVm
				{
					Id = x.Id, 
					SellingPrice = x.SellingPrice,
					Symbol = x.Symbol,
					Content = x.Content,
					SymbolId = x.SymbolId,
					ProfitRatio = x.ProfitRatio,
					PurcherPrice = x.PurcherPrice,
					ProductStatus = x.ProductStatus,
					SymbolName =   x.Symbol.Name,
					CreatedBy = _context.Users.Where(d=>d.Email == x.CreatedBy).Select(d=>d.FullName).FirstOrDefault() ?? "----", 
					CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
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
		public async Task<UpdateStockDto> Get(int id)
		{
			var obj = await _context.Stock.FirstOrDefaultAsync(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			
			return new UpdateStockDto
			{
				Id = obj.Id,
				SymbolId = obj.SymbolId,
				Content = obj.Content,
				SellingPrice = obj.SellingPrice,
				PurcherPrice = obj.PurcherPrice,
				ProfitRatio = obj.ProfitRatio,
				ProductStatus = obj.ProductStatus
			};
		}
		public async Task<ResponseDto> GetAllclosed(Pagination pagination, Query query)
		{
			var queryString = _context.Stock.Include(d => d.Symbol)
			 .Where(x => x.ProductStatus == ProductStatus.closed &&
			 !x.IsDelete
			 && (string.IsNullOrEmpty(query.GeneralSearch)
			 || x.Content.Contains(query.GeneralSearch))
 			 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
			 && (!query.SymbolId.HasValue || x.Symbols.Any(c => c.Id == query.SymbolId))
			&& (!query.From.HasValue || x.CreatedAt >= query.From)
			&& (!query.To.HasValue || x.CreatedAt <= query.To)).Include(s => s.Symbol);

			var dataCount = queryString.Count();
			var skipValue = pagination.GetSkipValue();

			var dataList = queryString.OrderByDescending(x => x.CreatedAt).Skip(skipValue).Take(pagination.PerPage)
				.Select(x => new StockVm
				{
					Id = x.Id,
					SellingPrice = x.SellingPrice,
					Symbol = x.Symbol,
					Content = x.Content,
					SymbolId = x.SymbolId,
					ProfitRatio = x.ProfitRatio,
					PurcherPrice = x.PurcherPrice,
					ProductStatus = x.ProductStatus,
					SymbolName = x.Symbol.Name,
					CreatedBy = _context.Users.Where(d => d.Email == x.CreatedBy).Select(d => d.FullName).FirstOrDefault() ?? "----",
					ClosedBy = _context.Users.Where(d => d.Email == x.ClosedBy).Select(d => d.FullName).FirstOrDefault() ?? "----",
					ClosedAt = x.ClosedAt, 
					CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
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

		public async Task<StockVm> Update(UpdateStockDto dto, string UserEmail)
		{
			var product = await _context.Stock.FirstOrDefaultAsync(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted"); 
			
			product.SellingPrice = dto.SellingPrice;
			product.Content = dto.Content;
			product.SymbolId = dto.SymbolId ?? 0;
			product.ProfitRatio = dto.ProfitRatio;
			product.PurcherPrice = dto.PurcherPrice;
			product.ProductStatus = dto.ProductStatus;
			product.UpdatedBy = UserEmail;
			product.UpdatedAt = DateTime.Now;
			
			_context.Stock.Update(product);
			await _context.SaveChangesAsync();
			
			return new StockVm
			{
				Id = product.Id,
				SymbolId = product.SymbolId,
				Content = product.Content,
				SellingPrice = product.SellingPrice,
				PurcherPrice = product.PurcherPrice,
				ProfitRatio = product.ProfitRatio,
				ProductStatus = product.ProductStatus
			};
		}


		public async Task<List<BaseVm>> List()
		{
			var list = _context.Stock;

			return await list.AsNoTracking().Select(x => new BaseVm
			{
  
			}).ToListAsync();
		}

	}
}
