using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    [Authorize(Policy = "RequireAdminAccess")]
    [Authorize]
    public class HomeBaseController : BaseController
    {
        public HomeBaseController(ApplicationDbContext context) : base(context)
        {
        }
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
