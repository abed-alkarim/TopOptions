using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Slider;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.TopOptions_Settings;

namespace TopOptions.Infrastructure.Moduls.Slider
{
    public interface ISliderService
    {

        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateSliderDto> Get(int id);
        public Task<SliderVm> Create(CreateSliderDto dto, string userId);
        public Task<SliderVm> Update(UpdateSliderDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
        public Task<List<BaseVm>> List();

    }
}
