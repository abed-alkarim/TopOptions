using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TOOP.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.TopOptionSetting;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.TopOptions_Settings;
using TopOptions.Infrastructure.Utility;

namespace TopOptions.Infrastructure.Moduls.FAQ
{
    public class FAQService : IFAQService
    {


        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public FAQService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<bool> Active(int id, string userId)
        {
            var FAQ = await _context.FAQ.FirstOrDefaultAsync(x => x.Id == id);
            if (FAQ == null)
                throw new OFErrorException("ItemNotFound");
            if (FAQ.IsDelete)
                throw new OFErrorException("ItemDeleted");
            FAQ.IsActive = !FAQ.IsActive;
            FAQ.UpdatedBy = userId;
            FAQ.UpdatedAt = DateTime.Now;
            _context.FAQ.Update(FAQ);
            await _context.SaveChangesAsync();
            return FAQ.IsActive;
        }
        public async Task<FAQVm> Create(CreateFAQDto dto, string? userId)
        {
            var FAQ = _mapper.Map<CreateFAQDto, TopOptions.Models.Entities.Settings.FAQ>(dto);
            FAQ.CreatedBy = userId;
            FAQ.IsActive = true;
            _context.FAQ.Add(FAQ);
            await _context.SaveChangesAsync();
            return _mapper.Map<TopOptions.Models.Entities.Settings.FAQ, FAQVm>(FAQ);
        }
        public async Task<bool> Delete(int id, string userId)
        {
            var FAQ = await _context.FAQ.FirstOrDefaultAsync(x => x.Id == id);
            if (FAQ == null)
                throw new OFErrorException("ItemNotFound");
            if (FAQ.IsDelete)
                throw new OFErrorException("ItemDeleted");
            FAQ.IsDelete = true;
            FAQ.UpdatedBy = userId;
            FAQ.UpdatedAt = DateTime.Now;
            _context.FAQ.Update(FAQ);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
        {
            var queryString = _context.FAQ
                .Where(x =>
            !x.IsDelete
             && (string.IsNullOrEmpty(query.GeneralSearch)
             || x.Name.Contains(query.GeneralSearch) || x.Answer.Contains(query.GeneralSearch)));
            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();
            var dataList = await queryString.Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new FAQVm
                {
                    Id = x.Id,
                    CreatedAt = x.CreatedAt.HasValue ? x.CreatedAt.Value.ToString("dd/MM/yyyy") : "---",
                    Name = x.Name,
                    IsActive = x.IsActive,
                }).OrderByDescending(x => x.Id).ToListAsync();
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
        public async Task<UpdateFAQDto> Get(int id)
        {
            var FAQ = await _context.FAQ.FirstOrDefaultAsync(x => x.Id == id);
            if (FAQ == null)
                throw new OFErrorException("ItemNotFound");
            if (FAQ.IsDelete)
                throw new OFErrorException("ItemDeleted");
            return _mapper.Map<TopOptions.Models.Entities.Settings.FAQ, UpdateFAQDto>(FAQ);
        }
        public async Task<FAQVm> Update(UpdateFAQDto dto, string userId)
        {
            var FAQ = await _context.FAQ.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (FAQ == null)
                throw new OFErrorException("ItemNotFound");
            if (FAQ.IsDelete)
                throw new OFErrorException("ItemDeleted");
            FAQ.Name = dto.Name;
            FAQ.Answer = dto.Answer;
            FAQ.UpdatedBy = userId;
            FAQ.UpdatedAt = DateTime.Now;

            _context.FAQ.Update(FAQ);
            await _context.SaveChangesAsync();
            return _mapper.Map<TopOptions.Models.Entities.Settings.FAQ, FAQVm>(FAQ);
        }
        //public async Task<List<BaseVm>> List()
        //{
        //    return await _context.FAQ.Where(x => !x.IsDelete && x.IsActive)
        //        .AsNoTracking()
        //        .Select(x => new BaseVm
        //        {
        //            Id = x.Id,
        //            Name = x.Name,
        //            a = x.Answer

        //        }).ToListAsync();
        //}
    }
}
