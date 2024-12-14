using AutoMapper;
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
		private readonly IMapper _mapper; 
		public StockService(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper; 
		}


		public async Task<StockVm> Close(UpdateStockDto dto, string UserEmail)
		{
			var product = _context.Stock.FirstOrDefault(x => x.Id == dto.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted");

			product.ProductStatus = ProductStatus.closed;
			product.PurcherPrice = dto.PurcherPrice;


			decimal profit = dto.PurcherPrice - product.SellingPrice;
			decimal profitRatio = (profit / product.SellingPrice) * 100;
			product.ProfitRatio = profitRatio;

			product.ClosedAt = DateTime.Now;
			product.ClosedBy = UserEmail;
			_context.Stock.Update(product);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.Stock.Stock, StockVm>(product);
		}
		public async Task<bool> Active(int id, string EmailUser)
		{
			var coupon =  _context.Stock.FirstOrDefault(x => x.Id == id);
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
			var obj = _mapper.Map<CreateStockDto, TopOptions.Models.Entities.Stock.Stock>(dto);
			obj.CreatedBy = EmailUser;
			obj.IsActive = true;
			obj.IsDelete = false;
			obj.ProductStatus = ProductStatus.Open;

			

			_context.Stock.Add(obj);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.Stock.Stock, StockVm>(obj);
		}
		public async  Task<bool> Delete(int id, string EmailUser)
		{
			var coupon =  _context.Stock.FirstOrDefault(x => x.Id == id);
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
			var obj =  _context.Stock.FirstOrDefault(d => d.Id == id);
			if (obj == null)
				throw new OFErrorException("ItemNotFound");
			if (obj.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var res = _mapper.Map<TopOptions.Models.Entities.Stock.Stock, UpdateStockDto>(obj);
			return res;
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

		public async Task<StockVm> Update(UpdateStockDto x, string UserEmail)
		{
			var product =  _context.Stock.FirstOrDefault(x => x.Id == x.Id);
			if (product == null)
				throw new OFErrorException("ItemNotFound");
			if (product.IsDelete)
				throw new OFErrorException("ItemDeleted"); 
			product.Id = x.Id;
			product.SellingPrice = x.SellingPrice;
			product.Symbol = x.Symbol;
			product.Content = x.Content;
			product.SymbolId = x.SymbolId;
			product.ProfitRatio = x.ProfitRatio;
			product.PurcherPrice = x.PurcherPrice;
			product.ProductStatus = x.ProductStatus;
			
			product.UpdatedBy = UserEmail; 
			_context.Stock.Update(product);
			await _context.SaveChangesAsync();
			return _mapper.Map<TopOptions.Models.Entities.Stock.Stock, StockVm>(product);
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
