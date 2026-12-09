using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;


namespace mantis_tests
{
	[TestFixture]
	public class LoadProjectTests : TestBase
	{
		//[TestFixtureSetUp]		

		[Test]
		public void LoadProjectTest()
		{
			AccountData account = new AccountData()
			{
				Name = "Administrator",
				Password = "root",
				Email = "adm@localhost.localdomain"
			};
			SetupLogin();
			ProjectData project = new ProjectData()
			{
				Name = "Project"+ DateTime.Now,
				Description = GenerateRandomString(10)
			};
			//app.Login.Login(account);
			List<ProjectData> oldProjects = app.Project.GetProjectsList(); // получить начальный список проектов
			app.Project.AddNew(project);
			//System.Threading.Thread.Sleep(3000);

			// проверка

			List<ProjectData> newProjects = app.Project.GetProjectsList();
			oldProjects.Add(project);
			oldProjects.Sort();
			newProjects.Sort();			
			Assert.AreEqual(oldProjects, newProjects);
			Assert.AreEqual(oldProjects.Count, newProjects.Count);
		
		}

	//	[TestFixtureTearDown]
		

	}
}
