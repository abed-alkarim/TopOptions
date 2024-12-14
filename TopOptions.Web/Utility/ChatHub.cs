using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TopOptions.Data;

namespace TopOptions.Web.Utility
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendMessage(string user, string message)
        {
            // Send message to clients
            //await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            // Get the user id and device id from the Context
            var userId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var deviceId = Context.ConnectionId;

            // Remove the record from UserDeviceMap table
            var userDeviceMap = await _context.UserDeviceMap.FirstOrDefaultAsync(x => x.UserId == userId && x.DeviceId == deviceId);
            if (userDeviceMap != null)
            {
                _context.UserDeviceMap.Remove(userDeviceMap);
                await _context.SaveChangesAsync();
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
