using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Analysis;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Analytics;

namespace TopOptions.Infrastructure.Moduls.Analytics
{
  public  interface IAnalyticsService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateAnalysisDto> Get(int id);
        public Task<AnalyticsVm> Create(CreateAnalysisDto dto, string userId);
        public Task<AnalyticsVm> Update(UpdateAnalysisDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
        public  Task<AnalyticsVm> Details(int id);
        public Task<List<BaseVm>> List();
    }
}
