 
using System;
using TopOptions.Models.Enums;

namespace TopOptions.Models.DTOs.Helpers
{
    public class Query
    {
        public string GeneralSearch { get; set; }

        public int? Status { get; set; }
		public TicketStatus TicketStatus { get; set; }
		public int? TypeId { get; set; }
		public int? SingleTypeId { get; set; }
		public int? SymbolId { get; set; }
		public int? StrikeId { get; set; } 

		public int? IsActive { get; set; }
		public DateTime? From { get; set; }
		public DateTime? To { get; set; }
		
	}
}
