using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.NewRecommendations;
using TopOptions.Models.Entities.Plan;
using TopOptions.Models.Entities.SingleRecommendations;
using TopOptions.Models.ViewModel.HomePage;

namespace TopOptions.Models.ViewModel.ClientPortal
{
   public  class HomePageVM
    {
        public TopOptions.Models.Entities.Plan.ProductPlan ProductPlan { get; set; } 
        public TopOptions.Models.Entities.Plan.CoursePlan CoursePlan { get; set; }
        public List<TopOptions.Models.Entities.TopOptions_Settings.Slider> SliderList { get; set; } 
        public List<TopOptions.Models.Entities.TopOptions_Settings.Ads> AdsList { get; set; } 
        public List<TopOptions.Models.Entities.Analysis.Analysis> AnalysesList { get; set; }
        public List<TopOptions.Models.Entities.Blog.Blog> BlogList { get; set; }
        public List<TopOptions.Models.Entities.Settings.FAQ> FAQList { get; set; }
        
        public  List<RecentProductVm>  RecentProductVmList { get; set; }  
        public BaseProductVm BaseProductVmList { get; set; }
        public List<object> AllRecords { get; set; } 


    }
}
