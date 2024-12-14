using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Ads;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.TopOptions_Settings;

namespace TopOptions.Infrastructure.Moduls.Ads
{
    public interface IAdsService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateAdsDto> Get(int id);
        public Task<AdsVm> Create(CreateAdsDto dto, string userId);
        public Task<AdsVm> Update(UpdateAdsDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
        public Task<List<BaseVm>> List();
    }
}
