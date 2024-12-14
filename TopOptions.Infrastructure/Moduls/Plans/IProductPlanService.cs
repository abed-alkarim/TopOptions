using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Plan;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Infrastructure.Moduls.Plans
{
    public interface IProductPlanService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateProductPlanDto> Get(int id);
        public Task<ProductPlanVm> Create(CreateProductPlanDto dto, string UserEmail);
        public Task<ProductPlanVm> Update(UpdateProductPlanDto dto, string UserEmail);
        public Task<bool> Delete(int id, string EmailUser);
        public Task<bool> Active(int id, string EmailUser);

        public Task<List<BaseVm>> List();
    }
}
