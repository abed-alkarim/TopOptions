using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TopOptions.Web.Utility
{
    public class UserStatusHub : Hub
    {
        public async Task UpdateUserStatus(string userId, bool isOnline)
        {
            // Update the user's status in the database
            // ...

            // Notify all connected clients that the user's status has changed
            await Clients.All.SendAsync("UserStatusChanged", userId, isOnline);
        }
    }
}
