using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; 
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.HomePage;
using TopOptions.Models.DTOs.Contact;
using TopOptions.Models.Enums;
using TopOptions.Models.ViewModel.ClientPortal;

namespace TopOptions.Web.Controllers
{
  
    public class SettingController : BaseController
    {
		private readonly IHomePageService _homePageService;
         public SettingController(ApplicationDbContext context, IHomePageService IHomePageService ) : base(context)
        {
             _homePageService = IHomePageService;
        }


        public IActionResult Contact()
        {
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Contact(ContactDto contact)
        {
            await _homePageService.AddContactMessage(contact);
            return RedirectToAction("Contact");
        }

        public IActionResult FAQs()
        {

            var viewModel = new HomePageVM
            {
                FAQList = _context.FAQ.Where(d => d.IsActive == true && !d.IsDelete).ToList()
            };

            return View(viewModel);

        }




        public async Task<IActionResult> About()
        {
            return View(await _homePageService.Get(PageType.About));
        }
        public async Task<IActionResult> PrivacyPolicy()
        {
            return View(await _homePageService.Get( PageType.PrivacyPolicy));
        }
        public async Task<IActionResult> UsagePolicy()
        {
            return View(await _homePageService.Get(PageType.UsagePolicy));
        }
        
    }
}
