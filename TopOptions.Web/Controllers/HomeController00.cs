using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Web.Models;

namespace TopOptions.Web.Controllers
{ 
    public class HomeController00 : Controller
    {
        private readonly ILogger<HomeController00> _logger;

        public HomeController00(ILogger<HomeController00> logger)
        {
            _logger = logger;
        }

        public IActionResult Indexv1()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult regiserations()
        {
            return View();
        }

        public IActionResult Tickets()
        {
            return View();
        }

        public IActionResult TicketDetailes()
        {
            return View();
        }

        public IActionResult Analytics()
        {
            return View();
        }

        public IActionResult Recomendations()
        {
            return View();
        }

        public IActionResult ForgetPasswod()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult NewPasswordd()
        {
            return View();
        }


        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
