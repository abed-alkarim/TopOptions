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
    public interface ICoursePlanService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateCoursePlanDto> Get(int id);
        public Task<CoursePlanVm> Create(CreateCoursePlanDto dto, string UserEmail);
        public Task<CoursePlanVm> Update(UpdateCoursePlanDto dto, string UserEmail);
        public Task<bool> Delete(int id, string EmailUser);
        public Task<bool> Active(int id, string EmailUser);

        public Task<List<BaseVm>> List();
    }
}
