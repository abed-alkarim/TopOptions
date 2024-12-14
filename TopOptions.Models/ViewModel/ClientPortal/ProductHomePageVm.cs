using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.NewRecommendations;
using TopOptions.Models.Entities.SingleRecommendations;

namespace TopOptions.Models.ViewModel.ClientPortal
{
    public class ProductHomePageVm
    {
        
        public List<SingleRecommendation> ClosedSingleRecommendationList { get; set; }
        public List<SingleRecommendation> SingleRecommendationList { get; set; }
        public List<SCRecommendations> StrategicRecList { get; set; }
        public List<TopOptions.Models.Entities.Stock.Stock> StockList { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public string ActiveTab { get; set; }
    }
}
