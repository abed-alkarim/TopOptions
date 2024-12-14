

using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Contact;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers; 

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class ContactsController : BaseController
    {
        private readonly IContactService _contactService;
        public ContactsController(ApplicationDbContext context, IContactService contactService) : base(context)
        {
            _contactService = contactService;
        }

        [NewAuthorise(AppPermission.Show_Contact)]
        public async Task<IActionResult> GetAll(Pagination pagination, Query query)
        {
            var res = await _contactService.GetAll(pagination, query);
            return Json(res);
        }
        [NewAuthorise(AppPermission.Show_Contact)] 
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public   IActionResult UpdateStatus(int id)
        {
            var res =  _contactService.UpdateStatus(id);
            return RedirectToAction("Index");
        }

        
    }
}

