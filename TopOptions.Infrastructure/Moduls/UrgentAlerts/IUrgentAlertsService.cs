using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.UrgentAlerts;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.UrgentAlerts;

namespace TopOptions.Infrastructure.Moduls.UrgentAlerts
{ 
    public interface IUrgentAlertsService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateUrgentAlertDto> Get(int id);
        public Task<UrgentAlertVm> Create(CreateUrgentAlertDto dto, string userId);
        public Task<UrgentAlertVm> Update(UpdateUrgentAlertDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
        public Task<List<UrgentAlertVm>> List();
    }
}
