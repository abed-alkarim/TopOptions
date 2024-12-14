using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TOOP.Infrastructure.Utility;
using TopOptions.Models.DTOs;
using TopOptions.Models.DTOs.Accessories;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Accessories;
using TopOptions.Infrastructure.Utility;

namespace TopOptions.Infrastructure.Moduls.Accessories.SingleType
{
    public class SingleTypeService : ISingleTypeService

    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public SingleTypeService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }



      
        public async Task<bool> Active(int id, string EmailUser)
        {
            var coupon = await _context.SingleType.FirstOrDefaultAsync(x => x.Id == id);
            if (coupon == null)
                throw new OFErrorException("ItemNotFound");
            if (coupon.IsDelete)
                throw new OFErrorException("ItemDeleted");
            coupon.IsActive = !coupon.IsActive;
            coupon.UpdatedBy = EmailUser;
            coupon.UpdatedAt = DateTime.Now;
            _context.SingleType.Update(coupon);
            await _context.SaveChangesAsync();
            return coupon.IsActive;
        }
        public async Task<SingleTypeVm> Create(CreateAccessoriesDto dto, string EmailUser)
        {
            var obj = _mapper.Map<CreateAccessoriesDto, TopOptions.Models.Entities.SingleRecommendations.SingleType>(dto);
            obj.CreatedBy = EmailUser;
            obj.IsDelete = false;
            obj.IsActive = true;
            _context.SingleType.Add(obj);
            await _context.SaveChangesAsync();
            return _mapper.Map<TopOptions.Models.Entities.SingleRecommendations.SingleType, SingleTypeVm>(obj);
        }
        public async Task<bool> Delete(int id, string EmailUser)
        {
            var coupon = await _context.SingleType.FirstOrDefaultAsync(x => x.Id == id);
            if (coupon == null)
                throw new OFErrorException("ItemNotFound");
            if (coupon.IsDelete)
                throw new OFErrorException("ItemDeleted");
            coupon.IsDelete = true;
            coupon.UpdatedBy = EmailUser;
            coupon.UpdatedAt = DateTime.Now;
            _context.SingleType.Update(coupon);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
        {
            var queryString = _context.SingleType
                .Where(x => (string.IsNullOrEmpty(query.GeneralSearch) || x.Name.Contains(query.GeneralSearch))
                 && (!query.IsActive.HasValue || (query.IsActive == 1 ? x.IsActive : !x.IsActive)));

            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();

            var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new SingleTypeVm
                {
                    Id = x.Id,
                    Name = x.Name,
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
        public async Task<UpdateAccessoriesDto> Get(int id)
        {
            var obj = await _context.SingleType.FirstOrDefaultAsync(d => d.Id == id);
            if (obj == null)
                throw new OFErrorException("ItemNotFound");
            if (obj.IsDelete)
                throw new OFErrorException("ItemDeleted");
            var res = _mapper.Map<TopOptions.Models.Entities.SingleRecommendations.SingleType, UpdateAccessoriesDto>(obj);
            return res;
        }
        public async Task<SingleTypeVm> Update(UpdateAccessoriesDto dto, string UserEmail)
        {
            var product = await _context.SingleType.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (product == null)
                throw new OFErrorException("ItemNotFound");
            if (product.IsDelete)
                throw new OFErrorException("ItemDeleted");

            product.Name = dto.Name;
            _context.SingleType.Update(product);
            await _context.SaveChangesAsync();
            return _mapper.Map<TopOptions.Models.Entities.SingleRecommendations.SingleType, SingleTypeVm>(product);
        }
        public async Task<List<BaseVm>> List()
        {
            var list = _context.SingleType;

            return await list.AsNoTracking().Select(x => new BaseVm
            {
                Id = x.Id,
                Name = x.Name,

            }).ToListAsync();
        }
    }
}
