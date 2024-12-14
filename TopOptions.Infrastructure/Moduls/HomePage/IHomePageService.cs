 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Contact;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Home_Page;
using TopOptions.Models.Enums;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.HomePage;
using TopOptions.Models.ViewModels.HomePage;

namespace TopOptions.Infrastructure.Moduls.HomePage
{
    public interface IHomePageService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query, PageType PageType);
        public Task<HomePageViewModel> Get(int  id,PageType PageType);
        public Task<HomePageViewModel> Get(PageType PageType);
        public Task<HomePageViewModel> Create(HomePageDto dto , PageType PageType);
        public Task<HomePageViewModel> Update(HomePageDto dto, PageType PageType);
        public Task<bool> Delete(int id);
        public Task<bool> Active(int id );
        public Task<List<BaseVm>> List( PageType PageType);
        public Task AddContactMessage(ContactDto dto);


    }
}
