using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Permission;
using TopOptions.Models.DTOs.Role;
using TopOptions.Models.ViewModel;

namespace TopOptions.Infrastructure.Moduls.Role
{
   public interface IRoleService
    {
        //Task<ResponseDto> GetAll(Pagination pagination, Query query);
        //Task<UpdateRoleDto> Get(int id);
        //Task Create(CreateRoleDto input, string userId);
        //Task Update(UpdateRoleDto input, string userId);
        //Task Delete(int id, string userId);
        //Task<List<BaseVm>> List();
        //Task<bool> Active(int id, string userId);



        Task<ResponseDto> GetAll(Pagination pagination, Query query);
        Task<UpdateRoleDto> Get(int id);
        Task Create(CreateRoleDto input, string userId);
        Task Update(UpdateRoleDto input, string userId);
        Task Delete(int id, string userId);
        Task<List<BaseVm>> List();
        List<PermissionDto> GetPermissions();
        Task<bool> Active(int id, string userId);

    }
}
