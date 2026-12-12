using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using NUnit.Framework;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
//using LinqToDB;


namespace mantis_tests 
{
	[TestFixture]
	public class AccountCreationTests : TestBase
	{
		[TestFixtureSetUp]

		public void SetupConfig()
		{
			app.FTP.BackupFile("/config_inc.php");
			using (Stream localFile = File.Open("config_inc.php", FileMode.Open)) 
			{
				app.FTP.Upload("/config_inc.php", localFile);
			}			
		}

		[Test]
		public void JamesTestAccountRegistration()
		{
			AccountData account = new AccountData()
			{
				Name = "projectmaker",
				Password = "pass",
				Email = "projectmaker@localhost.localdomain" };

			//	app.Admin.DeleteAccount(account);

			//app.James.Verify(account);
			app.James.Delete(account);
			app.James.Add(account);
			//Assert.IsTrue(app.James.Verify(account));
			app.Registration.Register(account);
		}

		[Test]
		public void AdminTestAccountRegistration()
		{
			AccountData account = new AccountData()
			{
				Name = "projectmaker",
				Password = "pass",
				Email = "projectmaker@localhost.localdomain"
			};
			List<AccountData> oldAccounts = app.Admin.GetAllAccounts(); // получить начальный список учеток
			AccountData existAccount =oldAccounts.Find(x=> x.Name==account.Name);
			if (existAccount != null)
			{	app.Admin.DeleteAccount(existAccount);	}

			//app.James.Verify(account);
			app.James.Delete(account);
			app.James.Add(account);
			//Assert.IsTrue(app.James.Verify(account));
			app.Registration.Register(account);
		}

		[TestFixtureTearDown]
		public void RestoreConfig()
		{
			app.FTP.RestoreBackupFile("/config_inc.php");			
		}

	}
}
