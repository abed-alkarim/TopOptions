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
using TopOptions.Models.Entities.Accessories;

namespace TopOptions.Infrastructure.Moduls.Accessories.Symobl
{
    public class SymoblService : ISymoblService
    {
        private readonly ApplicationDbContext _context;
        public SymoblService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Active(int id, string EmailUser)
        {
            var coupon = await _context.Symbol.FirstOrDefaultAsync(x => x.Id == id);
            if (coupon == null)
                throw new OFErrorException("ItemNotFound");
            if (coupon.IsDelete)
                throw new OFErrorException("ItemDeleted");
            coupon.IsActive = !coupon.IsActive;
            coupon.UpdatedBy = EmailUser;
            coupon.UpdatedAt = DateTime.Now;
            _context.Symbol.Update(coupon);
            await _context.SaveChangesAsync();
            return coupon.IsActive;
        }
        public async Task<SymoblVm> Create(CreateAccessoriesDto dto, string EmailUser)
        {
            var obj = new Symbol
            {
                Name = dto.Name,
                CreatedBy = EmailUser,
                IsDelete = false,
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _context.Symbol.Add(obj);
            await _context.SaveChangesAsync();
            
            return new SymoblVm
            {
                Id = obj.Id,
                Name = obj.Name
            };
        }
        public async Task<bool> Delete(int id, string EmailUser)
        {
            var coupon = await _context.Symbol.FirstOrDefaultAsync(x => x.Id == id);
            if (coupon == null)
                throw new OFErrorException("ItemNotFound");
            if (coupon.IsDelete)
                throw new OFErrorException("ItemDeleted");
            coupon.IsDelete = true;
            coupon.UpdatedBy = EmailUser;
            coupon.UpdatedAt = DateTime.Now;
            _context.Symbol.Update(coupon);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
        {
            var queryString = _context.Symbol
                .Where(x => (string.IsNullOrEmpty(query.GeneralSearch) || x.Name.Contains(query.GeneralSearch)));

            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();

            var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new SymoblVm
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
            var obj = await _context.Symbol.FirstOrDefaultAsync(d => d.Id == id);
            if (obj == null)
                throw new OFErrorException("ItemNotFound");
            if (obj.IsDelete)
                throw new OFErrorException("ItemDeleted");
            
            return new UpdateAccessoriesDto
            {
                Id = obj.Id,
                Name = obj.Name
            };
        }
        public async Task<SymoblVm> Update(UpdateAccessoriesDto dto, string UserEmail)
        {
            var product = await _context.Symbol.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (product == null)
                throw new OFErrorException("ItemNotFound");
            if (product.IsDelete)
                throw new OFErrorException("ItemDeleted");

            product.Name = dto.Name;
            product.UpdatedBy = UserEmail;
            product.UpdatedAt = DateTime.Now;
            _context.Symbol.Update(product);
            await _context.SaveChangesAsync();
            
            return new SymoblVm
            {
                Id = product.Id,
                Name = product.Name
            };
        }
        public async Task<List<BaseVm>> List()
        {
            var list = _context.Symbol;

            return await list.AsNoTracking().Select(x => new BaseVm
            {
                Id = x.Id,
                Name = x.Name,

            }).ToListAsync();
        }
    }
}
