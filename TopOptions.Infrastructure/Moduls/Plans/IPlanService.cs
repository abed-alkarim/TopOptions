
using System.Collections.Generic;
using System.Threading.Tasks; 
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModels.Plan;
using TopOptions.Models.DTOs.Plan;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Infrastructure.Moduls.Plans
{
    public interface IPlanService
    {
		Task<ResponseDto> GetAll(Pagination pagination, Query query);
		//Task<ResponseDto> History(Pagination pagination, Query query);
		public Task<List<PlanDto>> GetActivatedPlans();
        public Task<PlanViewModel> Get(int id);
        public Task<PlanVm> Create(PlanViewModel dto);
        public Task<PlanVm> Update(PlanViewModel dto);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
		public Task<List<BaseVm>> List();



		//Task<string> Purchase(int planId, int storeId, string userId, bool isArabic, string url);
		//public AllFeatureDto GetFeatures();
        //Task CheckPayment(ResponseChargeApi dto);
        //Task<CurrentPlanVm> GetCurrentPlan();
        //Task AutoPlanHandle();

    }
}
