using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;

namespace TopOptions.Infrastructure.Moduls.Contact
{
   public interface IContactService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<bool> UpdateStatus(int id);



    }
}
