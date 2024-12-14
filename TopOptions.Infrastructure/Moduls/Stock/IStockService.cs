using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Stock;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Stock;

namespace TopOptions.Infrastructure.Moduls.Stock
{
   public interface IStockService
    {
        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        Task<ResponseDto> GetAllclosed(Pagination pagination, Query query);
        public Task<UpdateStockDto> Get(int id);
        public Task<StockVm> Create(CreateStockDto dto, string userId);
        public Task<StockVm> Update(UpdateStockDto dto, string userId);
        public Task<StockVm> Close(UpdateStockDto dto, string userId);
        public Task<bool> Delete(int id, string userId);
        public Task<bool> Active(int id, string userId);

        
        public Task<List<BaseVm>> List();

    }
}
