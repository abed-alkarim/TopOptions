using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Image;
using TOOP.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.SingleRecommendation;
using TopOptions.Models.Entities.SingleRecommendations;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Recommendation;
using TopOptions.Infrastructure.Utility;
using Microsoft.AspNetCore.Mvc.Rendering;
using TopOptions.Models.Enums;

namespace TopOptions.Infrastructure.Moduls.Recommendations
{
    public class SingleRecommendations : ISingleRecommendations
    {


        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;


        public SingleRecommendations(ApplicationDbContext context, IMapper mapper, IImageService imageService)
        {
            _context = context;
            _mapper = mapper; 
        } 
        public async Task<SingleRecommendationVm> Close(UpdateSingleRecommendationDto dto, string UserEmail)
        {
            var product = _context.SingleRecommendation.FirstOrDefault(x => x.Id == dto.Id);
            if (product == null)
                throw new OFErrorException("ItemNotFound");
            if (product.IsDelete)
                throw new OFErrorException("ItemDeleted");

            product.ProductStatus = ProductStatus.closed;
            product.PurcherPrice = dto.PurcherPrice; 
            decimal profit = dto.PurcherPrice - product.Price;  
            decimal profitRatio = (profit / product.Price) * 100;   
            product.ProfitRatio = profitRatio;
             
            product.ClosedAt = DateTime.Now;
            product.ClosedBy = UserEmail;
             
            _context.SingleRecommendation.Update(product);
            await _context.SaveChangesAsync();
            return _mapper.Map<TopOptions.Models.Entities.SingleRecommendations.SingleRecommendation, SingleRecommendationVm>(product);
        } 
        public async Task<List<BaseVm>> List()
        {
            return await _context.SingleRecommendation
                .AsNoTracking()
                .Select(x => new BaseVm
                {

                }).ToListAsync();
        } 
        public async Task<bool> Active(int id)
        {

            var Product = await _context.SingleRecommendation.FirstOrDefaultAsync(x => x.Id == id);
            if (Product == null)
                throw new OFErrorException("ItemNotFound");
            if (Product.IsDelete)
                throw new OFErrorException("ItemDeleted");

            Product.IsActive = !Product.IsActive;
            Product.UpdatedAt = DateTime.Now;
            _context.SingleRecommendation.Update(Product);
            await _context.SaveChangesAsync();
            return Product.IsActive;
        }
        public async Task<SingleRecommendationVm> Create(CreateSingleRecommendationDto dto, string UserEmail)
        {
            var obj = _mapper.Map<CreateSingleRecommendationDto, SingleRecommendation>(dto);


            obj.SingleTypeId = (int)dto.SingleTypeId;
            obj.Strike = dto.Strike;
            obj.SymbolId = (int)dto.SymbolId;
            obj.Date = dto.Date;
            obj.Price = dto.Price;
            obj.CreatedAt = DateTime.Now;
            obj.CreatedBy = UserEmail;
            obj.ProductStatus = ProductStatus.Open;
            obj.IsActive = true;
            obj.ClosedBy = "";
            _context.SingleRecommendation.Add(obj);
            await _context.SaveChangesAsync();
            return _mapper.Map<SingleRecommendation, SingleRecommendationVm>(obj);
        }
        public async Task<bool> Delete(int id)
        {
            var Product = await _context.SingleRecommendation.FirstOrDefaultAsync(x => x.Id == id);
            if (Product == null)
                throw new OFErrorException("ItemNotFound");
            if (Product.IsDelete)
                throw new OFErrorException("ItemDeleted");
            Product.IsDelete = true;
            Product.UpdatedAt = DateTime.Now;
            _context.SingleRecommendation.Update(Product);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
        {
            var currentDate = DateTime.Now.Date;
            var queryString = _context.SingleRecommendation.Where(x =>
             !x.IsDelete && x.ProductStatus == ProductStatus.Open
             && (string.IsNullOrEmpty(query.GeneralSearch)
             || x.Notes.Contains(query.GeneralSearch) )
              && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
               && (!query.SymbolId.HasValue || x.SymbolId == query.SymbolId)
             && (!query.SingleTypeId.HasValue || x.SingleTypeId == query.SingleTypeId)
            && (!query.From.HasValue || x.CreatedAt >= query.From)
            && (!query.To.HasValue || x.CreatedAt <= query.To)).Include(d => d.SingleType).Include(d => d.Symbol);
  
            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();
            var dataList = await queryString.OrderByDescending(x => x.CreatedAt).Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new SingleRecommendationVm
                { 
                    TypeContent = x.TypeContent,
                    Id = x.Id,
                    SingleTypeId = x.SingleTypeId,
                    ProductStatus = x.ProductStatus,
                    Strike = x.Strike,
                    SymbolId = x.SymbolId,
                    Date = x.Date.Value.ToString("dd/MM/yyyy"),
                    Price = x.Price,
                    Notes = x.Notes,
                    CreatedAt = x.CreatedAt.Value.ToString("MM/dd/yyyy"),
                    IsActive = x.IsActive,
                    Symbol = x.Symbol.Name,
                    Type = x.SingleType.Name,
                    ProfitRatio = x.ProfitRatio,
                    PurcherPrice = x.PurcherPrice,
                    CreatedBy = _context.Users.Where(d => d.Email == x.CreatedBy).Select(d => d.FullName).FirstOrDefault() ?? "----",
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
        public async Task<ResponseDto> GetAllclosed(Pagination pagination, Query query)
        {
            var currentDate = DateTime.Now.Date;
            var queryString = _context.SingleRecommendation.Where(x =>
              !x.IsDelete && x.ProductStatus == ProductStatus.closed
              && (string.IsNullOrEmpty(query.GeneralSearch)
              || x.Notes.Contains(query.GeneralSearch))
               && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive))
               && (!query.SymbolId.HasValue || x.SymbolId == query.SymbolId)
             && (!query.SingleTypeId.HasValue || x.SingleTypeId == query.SingleTypeId)
             && (!query.From.HasValue || x.CreatedAt >= query.From)
             && (!query.To.HasValue || x.CreatedAt <= query.To)).Include(d => d.SingleType).Include(d => d.Symbol);
             
            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();
            var dataList = await queryString.OrderByDescending(x => x.CreatedAt).Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new SingleRecommendationVm
                {

                    TypeContent = x.TypeContent,
                    Id = x.Id,
                    SingleTypeId = x.SingleTypeId,
                    ProductStatus = x.ProductStatus,
                    Strike = x.Strike,
                    SymbolId = x.SymbolId,
                    Date = x.Date.Value.ToString("dd/MM/yyyy"),
                    Price = x.Price,
                    Notes = x.Notes,
                    CreatedAt = x.CreatedAt.Value.ToString("MM/dd/yyyy"),
                    CreatedBy = _context.Users.Where(d => d.Email == x.CreatedBy).Select(d => d.FullName).FirstOrDefault() ?? "----" ,
                    IsActive = x.IsActive,
                    Symbol = x.Symbol.Name,
                    Type = x.SingleType.Name,
                    ProfitRatio = x.ProfitRatio,
                    PurcherPrice = x.PurcherPrice,
                    ClosedBy = _context.Users.Where(d => d.Email == x.ClosedBy).Select(d => d.FullName).FirstOrDefault() ?? "----",
                    ClosedAt = x.ClosedAt.Value.ToString("MM/dd/yyyy : hh:mm")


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
        public async Task<UpdateSingleRecommendationDto> Get(int id)
        {
            var Product = await _context.SingleRecommendation
                .Include(x => x.SingleType)
                .Include(x => x.Symbol)
                .FirstOrDefaultAsync(x => x.Id == id);
            UpdateSingleRecommendationDto model = new UpdateSingleRecommendationDto
            {
                SymbolDrop = _context.Symbol.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList(),
                TypeDrop = _context.SingleType.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList(),

            };
            if (Product == null)
                throw new OFErrorException("ItemNotFound");
            if (Product.IsDelete)
                throw new OFErrorException("ItemDeleted");



            return _mapper.Map<SingleRecommendation, UpdateSingleRecommendationDto>(Product);
        }
        public async Task<SingleRecommendationVm> Update(UpdateSingleRecommendationDto dto, string UserEmail)
        {
            var product = await _context.SingleRecommendation.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (product == null)
                throw new OFErrorException("ItemNotFound");
            if (product.IsDelete)
                throw new OFErrorException("ItemDeleted");

            product.Id = dto.Id;
            product.SingleTypeId = (int)dto.SingleTypeId;
            product.Strike = dto.Strike;
            product.SymbolId = (int)dto.SymbolId;
            product.Date = dto.Date;
            product.Price = dto.Price;
            product.ProductStatus = dto.ProductStatus;
            product.UpdatedBy = UserEmail;
            product.UpdatedAt = DateTime.Now;



            _context.SingleRecommendation.Update(product);
            await _context.SaveChangesAsync();
            return _mapper.Map<SingleRecommendation, SingleRecommendationVm>(product);
        }


    }
}
