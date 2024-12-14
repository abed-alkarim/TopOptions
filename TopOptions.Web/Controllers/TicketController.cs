using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Tickets;
using TopOptions.Models.Auth;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Ticket;
using TopOptions.Web.Areas.AdminPortal.Filters;

namespace TopOptions.Web.Controllers
{
    [Authorize] 
    public class TicketController : BaseController
    {
        private readonly UserManager<TopOptionsUser> _userManager; 
        private readonly ITicketService _ticketService;
        public TicketController(ApplicationDbContext context, ITicketService ticketService , UserManager<TopOptionsUser>   userManager) : base(context)
        {
            _ticketService = ticketService;
             _userManager = userManager;
        }


        public async Task<IActionResult> TicketInfo(int? id)
        {
            return Json(await _ticketService.TicketDetails(id));
        }



        [HttpPost]
        public async Task<IActionResult> UpdateTicketStatus(int? id)
        { 
            return Json(await _ticketService.UpdateTicketStatus(id));
        }

        public async Task<IActionResult> Details(int id)
        {
            ViewBag.ticId = id;
            ViewBag.UserEmail = UserEmail;

            return View(await _ticketService.GetTicketContent(id, UserEmail));
        }

         
        public IActionResult Index()
        {
            return View();
        }
        
        public async Task<IActionResult> GetTicketContent(int Id  ,string UserEmail)
        {
           
            return Json(await _ticketService.GetTicketContent(Id, UserEmail));
        }


        


        public async Task<IActionResult> GetOpenTickets()
        {
           
            return Json(await _ticketService.GetOpenTickets(UserEmail));
        }
        public async Task<IActionResult> GetClosedTickets()
        {
           
            return Json(await _ticketService.GetClosedTickets(UserEmail));
        }
         
        public async Task<IActionResult> CreateTicket()
        {
             
            return View();
        }
         
        [HttpPost]
        public async Task<IActionResult> CreateTicket(CreateTicketDto dto)
        {

            await _ticketService.Create(dto, UserEmail);
            return RedirectToAction("Index");
        }
         
        [HttpPost]
        public async Task<IActionResult> CreateMessage(CreateTicketContentDto dto )
        {
            await _ticketService.CreateMassege(dto);
            return Ok();
        }


         
     
         
    }
}
