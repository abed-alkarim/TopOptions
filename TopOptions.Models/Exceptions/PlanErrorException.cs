using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Exceptions
{
	public class PlanErrorException : Exception
	{
		public PlanErrorException(string message) : base(message) { }
	}
}
