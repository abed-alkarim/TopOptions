using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Analysis;
using TopOptions.Models.DTOs.Blog;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Analytics;
using TopOptions.Models.ViewModel.Blog;

namespace TopOptions.Infrastructure.Moduls.Blog
{
  public  interface IBlogService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        public Task<UpdateBlogDto> Get(int id);
        public Task<BlogVm> GetRecord(int id);
        public Task<BlogVm> Create(CreateBlogDto dto, string userId);
        public Task<BlogVm> Update(UpdateBlogDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);
        public Task<List<BaseVm>> List();
    }
}
