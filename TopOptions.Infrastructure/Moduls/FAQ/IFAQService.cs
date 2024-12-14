using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.TopOptionSetting;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.TopOptions_Settings;

namespace TopOptions.Infrastructure.Moduls.FAQ
{
    public interface IFAQService
    { 
        Task<ResponseDto> GetAll(Pagination pagination, Query query  );
        public Task<UpdateFAQDto> Get(int id);
        public Task<FAQVm> Create(CreateFAQDto dto, string? userId);
        public Task<FAQVm> Update(UpdateFAQDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
        //public Task<List<BaseVm>> List();
        

    }
}
