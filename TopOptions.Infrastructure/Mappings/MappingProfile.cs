using AutoMapper;
using TopOptions.Models.DTOs.Slider;
using TopOptions.Models.Entities.TopOptions_Settings;
using TopOptions.Models.ViewModel.TopOptions_Settings;
using TopOptions.Models.DTOs.Ads;
using TopOptions.Models.DTOs.Role;
using TopOptions.Models.Moduls.Auth;
using TopOptions.Models.ViewModels.Role;
using TopOptions.Models.DTOs.Plan;
using TopOptions.Models.Entities.Plan;
using TopOptions.Models.ViewModel.Plan;
using TopOptions.Models.DTOs.User;
using TopOptions.Models.Auth;
using TopOptions.Models.ViewModels.User;
using TopOptions.Models.DTOs.TopOptionSetting;
using TopOptions.Models.Entities.Settings;
using TopOptions.Models.DTOs.Accessories;
using TopOptions.Models.Entities.Accessories;
using TopOptions.Models.ViewModel.Accessories;
using TopOptions.Models.Entities.SingleRecommendations;
using TopOptions.Models.DTOs;
using TopOptions.Models.Entities.Blog;
using TopOptions.Models.ViewModel.Blog;
using TopOptions.Models.DTOs.Blog;
using TopOptions.Models.DTOs.Analysis;
using TopOptions.Models.Entities.Analysis;
using TopOptions.Models.ViewModel.Analytics;
using TopOptions.Models.Entities.Ticket;
using TopOptions.Models.DTOs.Ticket;
using TopOptions.Models.ViewModel.Ticket;
using TopOptions.Models.Entities.UrgentAlerts;
using TopOptions.Models.DTOs.UrgentAlerts;
using TopOptions.Models.ViewModel.UrgentAlerts;
using TopOptions.Models.Entities;
using TopOptions.Models.ViewModel.HomePage;
using TopOptions.Models.DTOs.Home_Page;
using TopOptions.Models.Entities.NewRecommendations;
using TopOptions.Models.DTOs.NewRecommendationsDto;
using TopOptions.Models.ViewModel.Recommendation;
using TopOptions.Models.Entities.Stock;
using TopOptions.Models.DTOs.Stock;
using TopOptions.Models.DTOs.SingleRecommendation;
using TopOptions.Models.ViewModel.Stock;

namespace TopOptions.Infrastructure.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Slider Mappings
            CreateMap<CreateSliderDto, Slider>()
                .ForMember(dest => dest.ImgPath, opt => opt.Ignore()); // Handled manually in service
            CreateMap<Slider, SliderVm>();
            CreateMap<Slider, UpdateSliderDto>();

            // Ads Mappings
            CreateMap<CreateAdsDto, Ads>()
                .ForMember(dest => dest.ImgPath, opt => opt.Ignore()); // Handled manually in service
            CreateMap<Ads, AdsVm>();
            CreateMap<Ads, UpdateAdsDto>();

            // Role Mappings
            CreateMap<CreateRoleDto, Roles>();
            CreateMap<Roles, RoleVm>();
            CreateMap<Roles, UpdateRoleDto>();

            // ProductPlan Mappings
            CreateMap<CreateProductPlanDto, ProductPlan>();
            CreateMap<ProductPlan, ProductPlanVm>();
            CreateMap<ProductPlan, UpdateProductPlanDto>();

            // CoursePlan Mappings
            CreateMap<CreateCoursePlanDto, CoursePlan>();
            CreateMap<CoursePlan, CoursePlanVm>();
            CreateMap<CoursePlan, UpdateCoursePlanDto>();

            // User Mappings
            CreateMap<CreateUserDto, TopOptionsUser>();
            CreateMap<TopOptionsUser, UserVm>();
            CreateMap<TopOptionsUser, UpdateUserDto>();
            CreateMap<TopOptionsUser, UserProfileVm>();
            CreateMap<TopOptionsUser, UpgradeProductDto>();
            CreateMap<TopOptionsUser, UpgradeCourseDto>();

            // FAQ Mappings
            CreateMap<CreateFAQDto, FAQ>();
            CreateMap<FAQ, FAQVm>();
            CreateMap<FAQ, UpdateFAQDto>();

            // Accessories Mappings
            CreateMap<CreateAccessoriesDto, Symbol>();
            CreateMap<Symbol, SymoblVm>();
            CreateMap<Symbol, UpdateAccessoriesDto>();

            CreateMap<CreateAccessoriesDto, Strike>();
            CreateMap<Strike, StrikeVm>();
            CreateMap<Strike, UpdateAccessoriesDto>();

            CreateMap<CreateAccessoriesDto, Side>();
            CreateMap<Side, SideVm>();
            CreateMap<Side, UpdateAccessoriesDto>();

            CreateMap<CreateAccessoriesDto, TopOptions.Models.Entities.Accessories.Type>();
            CreateMap<TopOptions.Models.Entities.Accessories.Type, TypeVm>();
            CreateMap<TopOptions.Models.Entities.Accessories.Type, UpdateAccessoriesDto>();

            CreateMap<CreateAccessoriesDto, SingleType>();
            CreateMap<SingleType, SingleTypeVm>();
            CreateMap<SingleType, UpdateAccessoriesDto>();

            // Blog Mappings
            CreateMap<CreateBlogDto, Blog>();
            CreateMap<Blog, BlogVm>();
            CreateMap<Blog, UpdateBlogDto>();

            // Analytics Mappings
            CreateMap<CreateAnalysisDto, Analysis>();
            CreateMap<Analysis, AnalyticsVm>();
            CreateMap<Analysis, UpdateAnalysisDto>();

            // Ticket Mappings
            CreateMap<CreateTicketDto, Ticket>();
            CreateMap<Ticket, TicketHomePageVm>();
            CreateMap<Ticket, UpdateTicketDto>();
            CreateMap<CreateTicketContentDto, Message>();

            // Urgent Alerts Mappings
            CreateMap<CreateUrgentAlertDto, UrgentAlerts>();
            CreateMap<UrgentAlerts, UrgentAlertVm>();
            CreateMap<UrgentAlerts, UpdateUrgentAlertDto>();

            // HomePage Mappings
            CreateMap<HomePageDto, TopOptionsSPage>();
            CreateMap<TopOptionsSPage, HomePageViewModel>();

            // Recommendations Mappings
            CreateMap<CreateCRecommendationsDto, SCRecommendations>();
            CreateMap<SCRecommendations, UpdateCRecommendationsDto>();

            CreateMap<CreateSingleRecommendationDto, SingleRecommendation>();
            CreateMap<SingleRecommendation, SingleRecommendationVm>();
            CreateMap<SingleRecommendation, UpdateSingleRecommendationDto>();

            // Stock Mappings
            CreateMap<CreateStockDto, Stock>();
            CreateMap<Stock, StockVm>();
            CreateMap<Stock, UpdateStockDto>();

            // Recommendations Mappings (Additional)
            CreateMap<SCRecommendations, SRVm>()
                .ForMember(dest => dest.RecommendationName, opt => opt.MapFrom(src => src.SingleType != null ? src.SingleType.Name : "----"));
        }
    }
}
