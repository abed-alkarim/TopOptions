using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using  TopOptions.Web.Areas.AdminPortal.Filters;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Tickets;
using TopOptions.Models.Const;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Ticket;

namespace TopOptions.Web.Areas.AdminPortal.Controllers
{
    [Area("AdminPortal")]
    public class TicketController : BaseController
    { 
        private readonly ITicketService _ticketService;
        public TicketController(ApplicationDbContext context, ITicketService ITicketService) : base(context)
        {
            _ticketService = ITicketService; 
        }


       
        [NewAuthorise(AppPermission.Ticket)]
        [HttpPost]
        public async Task<JsonResult> GetAll(Pagination pagination, Query query)
        {
            var response = await _ticketService.GetAll(pagination, query);
            return Json(response);
        }

        [NewAuthorise(AppPermission.Ticket)]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(int id)
        {
            ViewBag.ticId = id;
            ViewBag.UserEmail = UserEmail;

            return View(await _ticketService.GetTicketContent(id, UserEmail));
        }
        [NewAuthorise(AppPermission.Ticket)]
        [HttpPost]
        public async Task<JsonResult> GetAllClosed(Pagination pagination, Query query)
        {
            var response = await _ticketService.GetAllClosed(pagination, query);
            return Json(response);
        }


        
        [NewAuthorise(AppPermission.Ticket)]
        public IActionResult Closed()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> CreateMessage(CreateTicketContentDto dto)
        {
            if (ModelState.IsValid)
            {
                await _ticketService.Replay(dto);
                return CreatedSuccessfully();
            }
            return ValidationFailedResponse();
        }
        public async Task<IActionResult> GetTicketContent(int Id)
        {

            return Json(await _ticketService.GetTicketContent(Id));
        }


       

         

        [HttpPost]
        public async Task<IActionResult> Replay(CreateTicketContentDto input)
        {
            if (ModelState.IsValid)
            { 
                await _ticketService.Replay(input);
                return CreatedSuccessfully(null, "/AdminPortal/Ticket/Index");
            }
            return ValidationFailedResponse();
        }


        public async Task<IActionResult> Close(int id)
        {
            return View(await _ticketService.Get(id));
        }

        public async Task<IActionResult> CloseTicket(UpdateTicketDto dto)
        {
            if (ModelState.IsValid)
            {
                await _ticketService.CloseTicket(dto, UserEmail);
                return UpdatedSuccessfully(null, "/AdminPortal/Ticket/Index");
            }
            return ValidationFailedResponse();
        }




         

        public async Task<IActionResult> List()
        {
            return Ok(await _ticketService.List());
        }
    }
}
