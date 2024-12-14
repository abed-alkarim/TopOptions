using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Infrastructure.Moduls.Tickets;
using TOOP.Infrastructure.Utility;
using TopOptions.Models.DTOs.Ticket;
using TopOptions.Models.Entities.Ticket;
using TopOptions.Models.Enums;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModel.Ticket;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Infrastructure.Utility;
using Microsoft.AspNetCore.SignalR;
using TopOptions.Web.Utility;
using TopOptions.Models.Entities.Notification;

namespace TopOptions.Infrastructure.Moduls.TSTickets
{
    public class Ticketservice : ITicketService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IImageService _ImageService;
        //private readonly IHubContext<NotificationHub> _hubContext;

        public Ticketservice(ApplicationDbContext context, /*IHubContext<NotificationHub>  hubContext,*/ IMapper mapper , IImageService IImageService)
        {
            _context = context;
            _mapper = mapper;
            _ImageService = IImageService;
            //_hubContext = hubContext;
        }

        public async Task<UpdateTicketDto> Get(int id)
        {
            var obj = await _context.Ticket.FirstOrDefaultAsync(d => d.Id == id);
            if (obj == null)
                throw new OFErrorException("ItemNotFound");
            if (obj.IsDelete)
                throw new OFErrorException("ItemDeleted");
            var res = _mapper.Map<Ticket, UpdateTicketDto>(obj);
            return res;
        }
         
        public async Task<List<TicketHomePageVm>> GetClosedTickets(string userEmail)
        {
            return await _context.Ticket
              .Where(x => (x.TicketStatus == TicketStatus.Closed) && x.CreatedBy == userEmail && !x.IsDelete && x.IsActive == true)
               .AsNoTracking()
               .Select(x => new TicketHomePageVm
               {
                   Id = x.Id,
                   Subject = x.Subject,
                   TicketStatus =  x.TicketStatus ,
                   CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
                   Title = x.Title

               }).ToListAsync();
        }

        public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
        {
            var currentDate = DateTime.Now.Date;
            var queryString = _context.Ticket
                .Where(x => x.TicketStatus == TicketStatus.Open 
               && (string.IsNullOrEmpty(query.GeneralSearch)) || x.ClientName.Contains(query.GeneralSearch) || x.Subject.Contains(query.GeneralSearch) ).Include(d => d.Messages);  
            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();
            var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new TicketHomePageVm
                {

                  Id =x.Id,
                  Subject=x.Subject,
                  TicketStatus =x.TicketStatus,
                  CreatedAt=x.CreatedAt.Value.ToString("dd/MM/yyyy"),
                  IsActive=x.IsActive,
                  UserName=x.CreatedBy,
                    Title = x.Title


                }).ToListAsync();
            var pages = pagination.GetPages(dataCount);
            return new ResponseDto
            {
                data = dataList,
                meta = new Meta
                {
                    page = pagination.Page,
                    perpage = pagination.PerPage,
                    pages = pages,
                    total = dataCount,
                }
            };
        }

        public async Task<ResponseDto> GetAllClosed(Pagination pagination, Query query)
        {
            var currentDate = DateTime.Now.Date;
            var queryString = _context.Ticket
                .Where(x => x.TicketStatus == TicketStatus.Closed 
               && (string.IsNullOrEmpty(query.GeneralSearch)) || x.ClientName.Contains(query.GeneralSearch) || x.Subject.Contains(query.GeneralSearch)).Include(d => d.Messages);
            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();
            var dataList = await queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new TicketHomePageVm
                {

                    Id = x.Id,
                    Subject = x.Subject,
                    TicketStatus = x.TicketStatus,
                    CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
                    IsActive = x.IsActive,
                    UserName = x.CreatedBy,
                    Title = x.Title


                }).ToListAsync();
            var pages = pagination.GetPages(dataCount);
            return new ResponseDto
            {
                data = dataList,
                meta = new Meta
                {
                    page = pagination.Page,
                    perpage = pagination.PerPage,
                    pages = pages,
                    total = dataCount,
                }
            };
        }

        public async Task<List<TicketHomePageVm>> GetOpenTickets(string userEmail)
        {
            return await _context.Ticket
               .Where(x => (x.TicketStatus == TicketStatus.Open) && x.CreatedBy == userEmail && !x.IsDelete && x.IsActive == true)
               .AsNoTracking()
               .Select(x => new TicketHomePageVm
               {
                   Id = x.Id,
                   Subject = x.Subject,
                   TicketStatus = x.TicketStatus ,
                   CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
                   UserName = x.CreatedBy ,
                   Title = x.Title
               }).ToListAsync();
        }
         
        public async Task<List<TicketHomePageVm>> List()
        {
            return await _context.Ticket
                .Where(x => !x.IsDelete && x.IsActive)
                .AsNoTracking()
                .Select(x => new TicketHomePageVm
                {
                    Id = x.Id,
                    Subject = x.Subject,
                    TicketStatus = x.TicketStatus,
                    CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
                }).ToListAsync();
        }

        public async Task<List<TicketContentHomePageVm>> GetTicketContent(int TicketId, string userEmail)
        {
            return await _context.Message.Include(s => s.Ticket)
                .Where(x => (x.TicketId == TicketId) && x.IsActive == true)

                .AsNoTracking()
                .Select(x => new TicketContentHomePageVm
                {
                    Id = x.Id,
                    TicketId = x.TicketId,
                    MessageContent = x.Content,
                    UserName = x.CreatedBy,
                    CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
                    IsActive = x.IsActive,
                    TicketStatus = x.MassegeType.ToString(),
                    IsReplay = x.IsReplay,
                    MainTicketStatus = x.Ticket.TicketStatus.ToString(),
                    TicketVm = _context.Ticket.Where(d=>d.Id == TicketId).Select(p => new TicketHomePageVm
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Subject = p.Subject,
                        UserName = p.ClientName,
                        Img = p.Img,
                    }).FirstOrDefault(),
                }).ToListAsync();
        }


        public async Task<TicketHomePageVm> TicketDetails(int? TicketId)
        {
            return await _context.Ticket.Where(d => d.Id == TicketId && d.IsActive == true).Select(p => new TicketHomePageVm
            {
                Id = p.Id,
                Title = p.Title,
                Subject = p.Subject,
                UserName = _context.Users.Where(d=>d.Email == p.ClientName).Select(d=>d.FullName).FirstOrDefault(),
                Img = p.Img,
            }).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateTicketStatus(int? id)
        { 
            var record = _context.Message.Where(d => d.TicketId == id && d.IsReplay == true && d.MassegeType == MassegeType.UnReaded).ToList(); 
            foreach (var item in record)
            {
                item.MassegeType = MassegeType.Readed;
                _context.Message.Update(item);
            } 
            // Save the changes to the database
            _context.SaveChanges();
            return true;
        }



        

        public async Task<List<TicketContentHomePageVm>> GetTicketContent(int TicketId)
        {
            return await _context.Message.Include(s => s.Ticket)
                .Where(x => (x.TicketId == TicketId) && x.IsActive == true)

                .AsNoTracking()
                .Select(x => new TicketContentHomePageVm
                {
                    Id = x.Id,
                    TicketId = x.TicketId,
                    MessageContent = x.Content,
                    UserName = x.CreatedBy,
                    CreatedAt = x.CreatedAt.Value.ToString("dd/MM/yyyy"),
                    IsActive = x.IsActive,
                    TicketStatus = x.MassegeType.ToString(),
                    IsReplay = x.IsReplay,
                    MainTicketStatus = x.Ticket.TicketStatus.ToString(),


                }).ToListAsync();
        }

        public async Task<TicketHomePageVm> Create(CreateTicketDto dto  , string userEmail /* , ItemType type*/)
        {
            var obj = _mapper.Map<CreateTicketDto, Ticket>(dto);
            obj.ClientName = userEmail;
            obj.CreatedBy = userEmail;
            obj.IsActive = true;
            obj.IsDelete = false;
            obj.TicketStatus = TicketStatus.Open;

            if (dto.img != null)
                obj.Img = await _ImageService.Save(dto.img, "top-options-images");


            _context.Ticket.Add(obj);
            await _context.SaveChangesAsync();
            return _mapper.Map<Ticket, TicketHomePageVm>(obj);
        }


         public async Task<bool> Delete(int id, string userEmail)
        {
            var obj = await _context.Ticket.FirstOrDefaultAsync(x => x.TicketStatus == TicketStatus.Closed && x.Id == id && x.CreatedBy == userEmail);
            if (obj == null)
                throw new OFErrorException("ItemNotFound");
            if (obj.IsDelete)
                throw new OFErrorException("ItemDeleted");
            obj.IsDelete = true;
            obj.UpdatedBy = userEmail;
            obj.UpdatedAt = DateTime.Now;
            _context.Ticket.Update(obj);
            await _context.SaveChangesAsync();
            return true;
        } 
        public async Task<bool> CreateMassege(CreateTicketContentDto dto )
        {
            var obj = _mapper.Map<CreateTicketContentDto, Message>(dto);
            obj.Content = dto.Massege;
            obj.TicketId = dto.ticketid;
            obj.CreatedBy = dto.EmailUser;
            obj.CreatedAt = DateTime.Now; 
            obj.MassegeType = MassegeType.UnReaded;
            obj.IsReplay = false;
            obj.IsActive = true; 
            obj.IsDelete = false; 
            _context.Message.Add(obj);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Replay(CreateTicketContentDto dto)
        {
            var obj = _mapper.Map<CreateTicketContentDto, Message>(dto);
            obj.Content = dto.Massege;
            obj.TicketId = dto.ticketid;
            obj.CreatedBy = "Top Options Team";
            obj.UserReplay = dto.CreateBy;
            obj.CreatedAt = DateTime.Now;
            obj.MassegeType = MassegeType.UnReaded; 
            obj.IsActive = true;
            obj.IsReplay = true;
            obj.IsDelete = false;
            var user = await _context.Users.Where(d => d.Email == dto.EmailUser).FirstOrDefaultAsync();
            var content = $"مرحبا عملينا العزيز لقد تم الرد على استفسار حضرتك على تذكرة رقم {dto.ticketid}  ";

            //await _hubContext.Clients.User(user.Id).SendAsync("ReceiveMessage", content);

            //_context.Notifications.Add(new Notification { Content= content , UserId = user.Id, Timestamp = DateTime.Now});
            _context.Message.Add(obj);
            await _context.SaveChangesAsync();
            return true;
        }
        public async  Task<TicketHomePageVm> CloseTicket(UpdateTicketDto dto, string UserEmail)
        {
            var coupon = _context.Ticket.FirstOrDefault(x => x.Id == dto.Id);
            if (coupon == null)
                throw new OFErrorException("ItemNotFound");
            if (coupon.IsDelete)
                throw new OFErrorException("ItemDeleted");

            coupon.TicketStatus = TicketStatus.Closed;
            coupon.UpdatedBy = UserEmail;
            coupon.UpdatedAt = DateTime.Now;
            _context.Ticket.Update(coupon);
            await _context.SaveChangesAsync();
            return _mapper.Map<Ticket, TicketHomePageVm>(coupon);


        }









    }
}
