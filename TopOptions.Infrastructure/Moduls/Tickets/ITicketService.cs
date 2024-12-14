using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Ticket;
using TopOptions.Models.Enums;
using TopOptions.Models.ViewModel.Ticket;

namespace TopOptions.Infrastructure.Moduls.Tickets
{
   public interface ITicketService
    {
        public Task<ResponseDto> GetAll(Pagination pagination, Query query); 
        public Task<List<TicketHomePageVm>> GetOpenTickets(string userEmail);
        public Task<List<TicketHomePageVm>> GetClosedTickets(string userEmail);
        public Task<List<TicketContentHomePageVm>> GetTicketContent(int TicketId, string userEmail);
        public Task<List<TicketContentHomePageVm>> GetTicketContent(int TicketId);
        public Task<bool> UpdateTicketStatus(int? id);


        
        public Task<List<TicketHomePageVm>> List();
        public Task<TicketHomePageVm> Create(CreateTicketDto dto , string userEmail);
        public  Task<bool> Delete(int id, string userEmail);
        public Task<bool> CreateMassege(CreateTicketContentDto dt );
        public Task<TicketHomePageVm> TicketDetails(int? TicketId);

        public Task<UpdateTicketDto> Get(int id);
        public Task<ResponseDto> GetAllClosed(Pagination pagination, Query query);

        public Task<bool> Replay(CreateTicketContentDto dto); 
        public Task<TicketHomePageVm> CloseTicket(UpdateTicketDto dto, string UserEmail);

    }
}
