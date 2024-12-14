using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModels.Contact;

namespace TopOptions.Infrastructure.Moduls.Contact
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _context;

        public ContactService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
        {
            var skipValue = (pagination.Page - 1) * pagination.PerPage;
            var queryData = _context.Contact.Where(x => !x.IsDelete).AsNoTracking().AsQueryable();

            var dataCount = await queryData.CountAsync();
            var dataList = await queryData.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
            .Select(core => new ContactVm()
            {
                Name = core.Name,
                Email = core.Email,
                MessageText = core.MessageText,
                Title = core.Title,
                PhoneNo = core.PhoneNo,
            }).ToListAsync();
            return new ResponseDto
            {
                data = dataList,
                meta = new Meta
                {
                    page = pagination.Page,
                    perpage = pagination.PerPage,
                    total = dataCount,
                }
            };
        }


        public async Task<bool> UpdateStatus(int id)
        {
           var record =  _context.Contact.Where(d => d.Id == id).FirstOrDefault();
            record.IsOpend = true;

            _context.Contact.Update(record);
            _context.SaveChanges();
            return true;
        }
    }
}
