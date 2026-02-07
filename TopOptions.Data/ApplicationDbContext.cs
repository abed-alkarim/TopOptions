

 using System;
using System.Collections.Generic;
using System.Text;
using TopOptions.Models.Auth;
using TopOptions.Models.Moduls.Auth;
using TopOptions.Models.Entities;
using TopOptions.Models.Entities.Contact;
using TopOptions.Models.Entities.Plan;
using TopOptions.Models.Entities.Settings;
using TopOptions.Models.Entities.SingleRecommendations;
using TopOptions.Models.Entities.Ticket;
using TopOptions.Models.Entities.TopOptions_Settings;
using TopOptions.Models.Entities.Accessories;
using TopOptions.Models.Entities.Analysis;
using TopOptions.Models.Enums;
using TopOptions.Models.Entities.NewRecommendations;
using TopOptions.Models.Entities.Stock;
using TopOptions.Models.Entities.Stores;
using TopOptions.Models.Entities.Blog;
using TopOptions.Models.Entities.Links;
using TopOptions.Models.Entities.Auth;
using TopOptions.Models.Entities.UrgentAlerts;
using TopOptions.Models.Entities.Notification;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
//using TopOptions.Models.Entities.Stores;

namespace TopOptions.Data
{
    public class ApplicationDbContext : IdentityDbContext<TopOptionsUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            //base.Database.EnsureCreated();

            base.OnModelCreating(builder);

            builder.Entity<Ticket>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Message>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Roles>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Contact>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Setting>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<FAQ>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Plan>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Slider>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Ads>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<PlanFeatrue>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<TopOptionsUser>().HasQueryFilter(d => !d.IsDelete);

            builder.Entity<SingleType>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<SingleRecommendation>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<PurchaseCoursePlanHistory>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<PurchaseProductPlanHistory>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<SCRecommendations>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Stock>().HasQueryFilter(d => !d.IsDelete);



            builder.Entity<TopOptions.Models.Entities.Accessories.Type>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Strike>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Symbol>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<Side>().HasQueryFilter(d => !d.IsDelete);
            builder.Entity<TopOptions.Models.Entities.SingleRecommendations.SingleType>().HasQueryFilter(d => !d.IsDelete);

            builder.Entity<SCRecommendations>().Property(e => e.ProfitRatio).HasColumnType("decimal(18,2)");
            builder.Entity<SCRecommendations>().Property(e => e.PurcherPrice).HasColumnType("decimal(18,2)");
            builder.Entity<SCRecommendations>().Property(e => e.SellingPrice).HasColumnType("decimal(18,2)");
            
            // Configure SingleTypeId foreign key relationship
            builder.Entity<SCRecommendations>()
                .HasOne(e => e.SingleType)
                .WithMany()
                .HasForeignKey(e => e.SingleTypeId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<SingleRecommendation>().Property(e => e.Price).HasColumnType("decimal(28,2)");
            builder.Entity<SingleRecommendation>().Property(e => e.ProfitRatio).HasColumnType("decimal(28,2)");
            builder.Entity<SingleRecommendation>().Property(e => e.PurcherPrice).HasColumnType("decimal(28,2)");

            builder.Entity<Stock>().Property(e => e.ProfitRatio).HasColumnType("decimal(18,2)");
            builder.Entity<Stock>().Property(e => e.PurcherPrice).HasColumnType("decimal(18,2)");
            builder.Entity<Stock>().Property(e => e.SellingPrice).HasColumnType("decimal(18,2)");



            //builder.Entity<TopOptionsSPage>().HasData(
            //         new TopOptionsSPage { Id = 1001, Name = "About Us", PageType = PageType.About , CreatedBy ="moh" , UpdatedBy="moh"},
            //         new TopOptionsSPage { Id = 1002, Name = "   Privacy Policy", PageType = PageType.PrivacyPolicy, CreatedBy = "moh", UpdatedBy = "moh" },
            //         new TopOptionsSPage { Id = 1003, Name = "  Usage Policy ", PageType = PageType.UsagePolicy, CreatedBy = "moh" });

            //builder.Entity<TopOptionsUser>().HasData(
            //         new TopOptionsUser {
            //             Email = "admin@top-options.com",
            //             UserName = "admin@top-options.com",
            //             UserType = UserType.Admin,
            //             FullName = "Admin",
            //             IsDelete = false,
            //             IsLocked = false, 
            //             IsFromManagement = true,
            //             PhoneNumberConfirmed = true,
            //             EmailConfirmed = true,
            //             IsActive = true,
            //             UserPassword = "admin@top-options.com",
            //             RolesId = 1,
            //         },


            //new TopOptionsUser { Id = 1002, Name = "   Privacy Policy", PageType = PageType.PrivacyPolicy, CreatedBy = "moh", UpdatedBy = "moh" },
            //new TopOptionsUser { Id = 1003, Name = "  Usage Policy ", PageType = PageType.UsagePolicy, CreatedBy = "moh" });


        }



        public DbSet<UrgentAlerts> UrgentAlerts { get; set; }
        public DbSet<UserDeviceMap> UserDeviceMap { get; set; }
        public DbSet<MainImg> MainImg { get; set; }
        public DbSet<SocialLinks> SocialLinks { get; set; }
        public DbSet<Blog> Blog { get; set; }
        public DbSet<SCRecommendations> SCRecommendations { get; set; }
        public DbSet<Stock> Stock { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Ads> Adss { get; set; }
        public DbSet<Roles> Role { get; set; }
        public DbSet<PurchaseProductPlanHistory> PurchaseProductPlanHistory { get; set; }
        public DbSet<PurchaseCoursePlanHistory> PurchaseCoursePlanHistory { get; set; }



        public DbSet<Contact> Contact { get; set; }
        public DbSet<Setting> Setting { get; set; }
 
        public DbSet<FAQ> FAQ { get; set; }
        public DbSet<Ticket> Ticket { get; set; }
        public DbSet<Message> Message { get; set; }

        public DbSet<SingleType> SingleType { get; set; }

        public DbSet<ProductPlan> ProductPlan { get; set; }
        public DbSet<CoursePlan> CoursePlan { get; set; }


        // SingleRecommendation
        public DbSet<Analysis> AnalyticsProduct { get; set; }
        public DbSet<SingleRecommendation> SingleRecommendation { get; set; }

        //  Maulti Recommendation


        //Accessories
        public DbSet<Side> Side { get; set; }
        public DbSet<Strike> Strike { get; set; }
        public DbSet<Symbol> Symbol { get; set; }
        public DbSet<TopOptions.Models.Entities.Accessories.Type> Type { get; set; }
        public DbSet<TopOptionsSPage> TopOptionsSPage { get; set; }

    }
}
