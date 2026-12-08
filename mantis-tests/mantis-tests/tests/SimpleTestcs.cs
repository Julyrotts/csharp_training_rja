using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using NUnit.Framework;
//using LinqToDB;


namespace mantis_tests
{
	[TestFixture]
	public class SimpleTestcs : TestBase
	{
		
		[Test]
		public void James()
		{
			AccountData account = new AccountData()
			{
				Name = "xxx",
				Password = "yyy",
				Email = "testuser@localhost.localdomain"
			};

			Assert.IsFalse(app.James.Verify(account));
			app.James.Add(account);
			Assert.IsTrue(app.James.Verify(account));
			app.James.Delete(account);
			Assert.IsFalse(app.James.Verify(account));

		}		


	}

}
