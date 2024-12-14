using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.NewRecommendationsDto;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Recommendation;

namespace TopOptions.Infrastructure.Moduls.Recommendations
{
    public interface IStrategicRecommendationService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        Task<ResponseDto> GetAllclosed(Pagination pagination, Query query);
        public Task<UpdateCRecommendationsDto> Get(int id);
        public Task<SRVm> Create(CreateCRecommendationsDto dto, string UserEmail);
        public Task<SRVm> Update(UpdateCRecommendationsDto dto, string UserEmail);
        public Task<SRVm> Close(UpdateCRecommendationsDto dto, string UserEmail);



        public Task<bool> Delete(int id, string EmailUser);
        public Task<bool> Active(int id, string EmailUser);
        public Task<List<BaseVm>> List();
    }
}
