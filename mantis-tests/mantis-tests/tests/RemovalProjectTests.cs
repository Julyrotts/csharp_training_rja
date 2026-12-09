using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using NUnit.Framework;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;


namespace mantis_tests
{
	[TestFixture]
	public class RemovalProjectTests : TestBase
	{
		// [TestFixtureSetUp]



		[Test]
		public void RemoveProjectTest()
		{
			AccountData account = new AccountData()
			{
				Name = "Administrator",
				Password = "root",
				Email = "adm@localhost.localdomain"
			};


			//app.James.Verify(account);
			app.James.Delete(account);
			app.James.Add(account);
			//Assert.IsTrue(app.James.Verify(account));
			app.Registration.Register(account);


		}

		//	[TestFixtureTearDown]


	}
}