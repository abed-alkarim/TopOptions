using TopOptions.Data;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Role;
using TopOptions.Infrastructure.Moduls.Role;
using TopOptions.Models.Const;
using  TopOptions.Web.Areas.AdminPortal.Filters;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class RoleController : BaseController
    {
        private readonly IRoleService _RoleService;
        public RoleController(IRoleService RoleService, ApplicationDbContext context) : base(context)
        {
            _RoleService = RoleService;
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Role)]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _RoleService.GetAll(pagination, query);
            return Json(response);
        }
        [NewAuthorise(AppPermission.Role)]
        public IActionResult Index()
        {
            return View();
        }
        [NewAuthorise(AppPermission.Create_Role)]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Create_Role)]
        public async Task<IActionResult> Create(CreateRoleDto input)
        {
            if (ModelState.IsValid)
            {
                await _RoleService.Create(input, UserId);
                return CreatedSuccessfully(null, "/AdminPortal/role/index");
            }
            return View(input);
        }
        [NewAuthorise(AppPermission.Update_Role)]
        public async Task<IActionResult> Edit(int id)
        {
            return View(await _RoleService.Get(id));
        }
        [HttpPost]
        [NewAuthorise(AppPermission.Update_Role)]
        public async Task<IActionResult> Edit(UpdateRoleDto input)
        {
            if (ModelState.IsValid)
            {
                await _RoleService.Update(input, UserId);
                return UpdatedSuccessfully(null, "/AdminPortal/role/index");
            }
            return View(input);
        }
        [NewAuthorise(AppPermission.Delete_Role)]
        public async Task<IActionResult> Delete(int id)
        {
            await _RoleService.Delete(id, UserId);
            return DeletedSuccessfully();
        }
        [NewAuthorise(AppPermission.Active_Role)]
        public async Task<IActionResult> Active(int id)
        {
            var isActive = await _RoleService.Active(id, UserId);
            return ActivatedSuccessfully(isActive);
        }
        public async Task<IActionResult> List()
        {
            return Ok(await _RoleService.List());
        }
        public IActionResult GetPermissions()
        {
            return Ok(_RoleService.GetPermissions());
        }
        //private readonly IRoleService _RoleService;
        //public RoleController(IRoleService RoleService, ApplicationDbContext context) : base(context)
        //{
        //    _RoleService = RoleService;
        //}
        //[HttpPost]
        //public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        //{
        //    var response = await _RoleService.GetAll(pagination, query);
        //    return Json(response);
        //}
        //public IActionResult Index()
        //{
        //    return View();
        //}
        //public IActionResult Create()
        //{
        //    return View();
        //}
        //[HttpPost]
        //public async Task<IActionResult> Create(CreateRoleDto input)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        await _RoleService.Create(input, UserId);
        //        return CreatedSuccessfully(null, "/role/index");
        //    }
        //    return View(input);
        //}
        //public async Task<IActionResult> Edit(int id)
        //{
        //    return View(await _RoleService.Get(id));
        //}
        //[HttpPost]
        //public async Task<IActionResult> Edit(UpdateRoleDto input)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        await _RoleService.Update(input, UserId);
        //        return UpdatedSuccessfully(null, "/role/index");
        //    }
        //    return View(input);
        //}
        //public async Task<IActionResult> Delete(int id)
        //{
        //    await _RoleService.Delete(id, UserId);
        //    return DeletedSuccessfully();
        //}
        //public async Task<IActionResult> Active(int id)
        //{
        //    var isActive = await _RoleService.Active(id, UserId);
        //    return ActivatedSuccessfully(isActive);
        //}
        //public async Task<IActionResult> List()
        //{
        //    return Ok(await _RoleService.List());
        //}

    }
}

