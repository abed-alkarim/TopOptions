using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TopOptions.Data;
using TopOptions.Models.Auth;

[assembly: HostingStartup(typeof(TopOptions.Web.Areas.AdminPortal.Identity.IdentityHostingStartup))]
namespace TopOptions.Web.Areas.AdminPortal.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
            });
        }
    }
}