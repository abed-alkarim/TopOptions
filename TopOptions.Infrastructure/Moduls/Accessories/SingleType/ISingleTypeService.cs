using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs;
using TopOptions.Models.DTOs.Accessories;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Accessories;

namespace TopOptions.Infrastructure.Moduls.Accessories.SingleType
{
   public interface  ISingleTypeService
    {

         Task<ResponseDto> GetAll(Pagination pagination, Query query);

        public Task<UpdateAccessoriesDto> Get(int id);
        public Task<SingleTypeVm> Create(CreateAccessoriesDto dto, string userId);
        public Task<SingleTypeVm> Update(UpdateAccessoriesDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
        public Task<List<BaseVm>> List();
    }
}
