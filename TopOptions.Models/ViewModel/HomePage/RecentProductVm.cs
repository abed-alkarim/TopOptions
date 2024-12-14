using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.Entities.NewRecommendations;
using TopOptions.Models.Entities.SingleRecommendations;
using TopOptions.Models.Enums;
using TopOptions.Models.ViewModel.Recommendation;

namespace TopOptions.Models.ViewModel.HomePage
{
    
    public class  RecentProductVm : BaseReturnVm
    {  
        // Stock 

        public string StockSymbolName { get; set; }
         public string StockContent { get; set; } 
        public decimal StockSellingPrice { get; set; }

        //SCRecommendations

        public int SCRecommendationsId { get; set; }
        public string SCRecommendationsTypeName { get; set; }
        public string SCRecommendationsSymbolName { get; set; }
        public decimal SCRecommendationsSellingPrice { get; set; }
        public decimal SCRecommendationsPurcherPrice { get; set; }
        public decimal SCRecommendationsProfitRatio { get; set; } 
        public string SCRecommendationsNotes { get; set; }
        public string SCRecommendationsDetails { get; set; }

        // Analysis

        public string AnalysisSubject { get; set; }
        public string AnalysisContent { get; set; }
        public string AnalysisImgUrl { get; set; }
        public string AnalysisType { get; set; }


        // single 
        public int singleStrike { get; set; }
        public DateTime? singleDate { get; set; }
        public decimal singlePrice { get; set; }
        public string? singleNotes { get; set; }
        public string singleTypeContent { get; set; }
        public string singleSymbol { get; set; }
        public string singleType { get; set; }

    }

    public class Record
    {
        // Define the properties of your record here
        public int Id { get; set; }
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
