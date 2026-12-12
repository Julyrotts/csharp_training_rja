using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using NUnit.Framework;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace mantis_tests
{
	public class AccountData
	{
		public string Name { get; set; } //= "";
		public string Password { get; set; }    //= "";
		public string Email { get; set; }
		public string Id { get; set; }


		/*public AccountData admin = new AccountData()
		{
			Name = "Administrator",
			Password = "root",
			Email = "adm@localhost.localdomain"
		};

		public AccountData account = new AccountData()
		{
			Name = "projectmaker",
			Password = "pass",
			Email = "projectmaker@localhost.localdomain"
		}; */
	}

}
