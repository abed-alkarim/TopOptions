
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.SingleRecommendation;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Recommendation;

namespace TopOptions.Infrastructure.Moduls.Recommendations
{
   public interface ISingleRecommendations
    {
        
           Task<ResponseDto> GetAllclosed(Pagination pagination, Query query);
           Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateSingleRecommendationDto> Get(int id);
        public Task<SingleRecommendationVm> Create(CreateSingleRecommendationDto dto , string UserEmail);
        public Task<SingleRecommendationVm> Update(UpdateSingleRecommendationDto dto, string UserEmail);
        public Task<SingleRecommendationVm> Close(UpdateSingleRecommendationDto dto, string UserEmail);
        public Task<bool> Delete(int idl);
        public Task<bool> Active(int id);
     
        public Task<List<BaseVm>> List();
        


    }
}
