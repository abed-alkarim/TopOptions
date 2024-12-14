using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Models.Exceptions
{
	public class OFErrorException : Exception
	{
		public OFErrorException(string message) : base(message) { }
	}
}
