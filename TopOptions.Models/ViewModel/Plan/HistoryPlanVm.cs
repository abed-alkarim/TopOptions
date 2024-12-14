using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.ViewModels.Plan
{
	public class HistoryPlanVm
	{
		public string UserName { get; set; }
		public string Name { get; set; }
		public string StartDate { get; set; }
		public string EndDate { get; set; }
		public string PurchaseDate { get; set; }
		public string Price { get; set; }
 	}
}
