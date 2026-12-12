using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace mantis_tests
{
	public class IssueData
	{
		public String Summary { get; set; }
		public String Description { get; set; }
		public String Category { get; set; }
		public String Project { get; set; }

	}
}
