using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModels.Plan;

namespace TopOptions.Infrastructure.Moduls.Plans
{
    public interface ISubscribeService
    {

        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        Task<bool> IsInPlan(string UserId);
        Task<CurrentPlanVm> UserPlan(string UserId);



 


    }
}
