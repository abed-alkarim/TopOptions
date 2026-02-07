using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TopOptions.Data;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TopOptions.Infrastructure.Moduls.Accessories.Al_Strike;
using TopOptions.Infrastructure.Moduls.Accessories.Side;
using TopOptions.Infrastructure.Moduls.Accessories.SingleType;
using TopOptions.Infrastructure.Moduls.Accessories.StrategicType;
using TopOptions.Infrastructure.Moduls.Accessories.Symobl;
using TopOptions.Infrastructure.Moduls.Ads;
using TopOptions.Infrastructure.Moduls.Analytics;
using TopOptions.Infrastructure.Moduls.Blog;
using TopOptions.Infrastructure.Moduls.Contact;
using TopOptions.Infrastructure.Moduls.FAQ;
using TopOptions.Infrastructure.Moduls.HomePage;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Infrastructure.Moduls.Plans;
using TopOptions.Infrastructure.Moduls.Recommendations;
using TopOptions.Infrastructure.Moduls.Role;
using TopOptions.Infrastructure.Moduls.Slider;
using TopOptions.Infrastructure.Moduls.Stock;
using TopOptions.Infrastructure.Moduls.TapPayments;
using TopOptions.Infrastructure.Moduls.Tickets;
using TopOptions.Infrastructure.Moduls.TSTickets;
using TopOptions.Infrastructure.Moduls.Users;
using TopOptions.Infrastructure.Moduls.UrgentAlerts;
using TopOptions.Infrastructure.Moduls.HttpRequests;
using TopOptions.Infrastructure.Moduls.Payment;
using TopOptions.Models.Auth;
using TopOptions.Models.General.ImageSettings;
using TOOP.Infrastructure.Courses;
using TOOP.Infrastructure.PricingPlans;
//using Twilio.Clients;
//using NodaTime;
  using System.Globalization;
using Microsoft.AspNetCore.Localization;
using NodaTime;


using TopOptions.Web.Utility;
using TopOptions.Web.Areas.ClientPortal.Utility;
using Microsoft.AspNetCore.Identity.UI.Services;


namespace TopOptions.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().SeedDb().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureHostConfiguration(config =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.ConfigureServices((hostContext, services) =>
                    {
                        IConfiguration configuration = hostContext.Configuration;


                        // Add your services here
                        services.AddAutoMapper(typeof(Program).Assembly, typeof(SliderService).Assembly);
                        services.AddDbContext<ApplicationDbContext>(options =>
                            options.UseSqlServer(configuration.GetConnectionString("DbConnection")));
                        services.AddDatabaseDeveloperPageExceptionFilter();
                        services.AddDefaultIdentity<TopOptionsUser>(options =>
                        {
                            options.SignIn.RequireConfirmedAccount = true;
                            options.Password.RequireDigit = false;
                            options.Password.RequiredLength = 6;
                            options.Password.RequireLowercase = false;
                            options.Password.RequireNonAlphanumeric = false;
                            options.Password.RequireUppercase = false;
                            options.SignIn.RequireConfirmedEmail = false;
                        }).AddEntityFrameworkStores<ApplicationDbContext>();


                        var apiKeyId = configuration["Polygon:ApiKeyId"];
                        var apiKeySecret = configuration["Polygon:ApiKeySecret"];
                        services.AddScoped<IUrgentAlertsService, UrgentAlertsService>();
                        services.AddScoped<IBlogService, BlogService>();
                        services.AddScoped<IPaymentService, PaymentService>();
                        services.AddScoped<IProductPlanService, ProductPlanService>();
                        services.AddScoped<ICoursePlanService, CoursePlanService>();
                        services.AddScoped<IHttpRequestService, HttpRequestService>();
                        services.AddScoped<ITapPaymentService, TapPaymentService>();
                        services.AddScoped<IStrategicRecommendationService, StrategicRecommendationService>();
                        services.AddScoped<IStockService, StockService>();
                        services.AddScoped<IImageService, ImageService>();
                        services.AddScoped<IContactService, ContactService>();

                        services.AddScoped<ISliderService, SliderService>();
                        services.AddScoped<IAdsService, AdsService>();
                        services.AddScoped<IUserService, UserService>();
                        services.AddScoped<ITicketService, Ticketservice>();
                        services.AddScoped<IRoleService, RoleService>();
                        services.AddScoped<ITypeService, TypeService>();
                        services.AddScoped<IStrikeService, StrikeService>();
                        services.AddScoped<ISingleTypeService, SingleTypeService>();
                        services.AddScoped<ISideService, SideService>();
                        services.AddScoped<ISymoblService, SymoblService>();
                        services.AddScoped<IAnalyticsService, AnalyticsService>();
                        services.AddScoped<ISingleRecommendations, SingleRecommendations>();
                        services.AddScoped<IHomePageService, HomePageService>();
                        services.AddScoped<IFAQService, FAQService>();
                        services.Configure<ImageSettings>(configuration.GetSection("ImageSettings"));
                        services.AddHttpClient();
                        services.AddMemoryCache();
                        services.AddHttpContextAccessor();
                        services.AddHttpClient<ICourseService, CourseService>(client =>
                        {

                            client.DefaultRequestHeaders.Add("accept", "application/json");
                            client.DefaultRequestHeaders.Add("Content-Type", "application/json");
                            client.DefaultRequestHeaders.Add("apiKey", "");
                        });
                        services.AddHttpClient<IPricingPlansService, PricingPlansService>(client =>
                        {
                            client.BaseAddress = new Uri("https://developers.teachable.com/v1");
                            client.DefaultRequestHeaders.Add("accept", "application/json");
                            client.DefaultRequestHeaders.Add("apiKey", "");
                        });
                        services.AddTransient<ICourseService, CourseService>();
                        services.AddHttpContextAccessor();
                        services.AddLocalization(options => options.ResourcesPath = "Resources");
                        services.AddTransient<ISmsSender, TwilioSmsSender>();
                        services.AddTransient<IEmailSender, EmailSender>();
                        services.Configure<AuthMessageSenderOptions>(configuration);
                        services.Configure<RequestLocalizationOptions>(options =>
                        {
                            options.DefaultRequestCulture = new RequestCulture("en-US");
                        });
                        services.Configure<RequestLocalizationOptions>(opts =>
                        {
                            var supportedCulures = new List<CultureInfo>
                            {
                                new CultureInfo("en-US"),
                            };
                            opts.DefaultRequestCulture = new RequestCulture("en-US");
                            opts.SupportedCultures = supportedCulures;
                            opts.SupportedUICultures = supportedCulures;
                        });
                        services.AddLogging();

                        services.AddSession(options =>
                        {
                            options.IdleTimeout = TimeSpan.FromMinutes(1);//You can set Time   
                        });
                        services.AddSingleton<IConfiguration>(configuration);



                        var timeZone = DateTimeZoneProviders.Tzdb["Asia/Riyadh"];
                        var interval = timeZone.GetZoneInterval(SystemClock.Instance.GetCurrentInstant());
                        var offset = interval.WallOffset;
                        TimeZoneInfo timeZoneInfo = TimeZoneInfo.CreateCustomTimeZone(
                          timeZone.Id,
                          offset.ToTimeSpan(),
                          timeZone.Id,
                          timeZone.Id
                        );
                        services.AddSingleton(timeZoneInfo);


                        services.AddAuthentication();
                        services.AddAuthorization(options =>
                        {
                            options.AddPolicy("RequireAdminAccess", policy =>
                            {
                                policy.RequireAuthenticatedUser();
                                // Add additional requirements here as needed, such as:
                                // policy.RequireRole("Admin");
                                // policy.RequireClaim("AdminAccess", "true");
                            });
                        });

                    })
                    .Configure(app =>
                    {


                        // Add your middleware and endpoints here
                        app.UseHttpsRedirection();
                        app.UseStaticFiles();
                        app.UseRouting();
                        app.UseSession();
                        app.UseAuthentication();
                        app.UseAuthorization();
                        app.UseEndpoints(endpoints =>
                        {
                             
                            endpoints.MapAreaControllerRoute(
                           name: "AdminPortal",
                           areaName: "AdminPortal",
                           pattern: "AdminPortal/{controller=HomeBase}/{action=Index}/{id?}");

                            //  endpoints.MapAreaControllerRoute(
                            //name: "ClientPortal",
                            //areaName: "ClientPortal",
                            //pattern: "ClientPortal/{controller=Home}/{action=Index}/{id?}");
                             
                            endpoints.MapControllerRoute(
                                name: "default",
                                pattern: "{controller=Home}/{action=SignIn}/{id?}");
                            endpoints.MapRazorPages();
                        });

                    });
                });
    }
}


 























//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(connectionString));
//builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddEntityFrameworkStores<ApplicationDbContext>();
//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseMigrationsEndPoint();
//}
//else
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");
//app.MapRazorPages();

//app.Run();
