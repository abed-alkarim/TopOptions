using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.SocialMedia;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.SocialMediaLinks;

namespace TopOptions.Infrastructure.Moduls.Links
{
  public interface  ISocialLinksService
    {
         
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateSocialMediaDto> Get(int id);
        public Task<SocialMediaVm> Create(CreateSocialMediaDto dto, string userId);
        public Task<SocialMediaVm> Update(UpdateSocialMediaDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
        public Task<List<BaseVm>> List();
    }
}
