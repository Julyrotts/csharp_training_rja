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
			
			SetupLogin();
			System.Threading.Thread.Sleep(1000);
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

		[Test]
		public void SOAPLoadProjectTest()
		{

			SetupLogin();
			System.Threading.Thread.Sleep(1000);
			ProjectData project = new ProjectData()
			{
				Name = "SOAPProject",
				Description = "SOAP Description"
			};
			AccountData account = new AccountData()
			{
				Name = "Administrator",
				Password = "root",
			};

			//Mantis.ProjectData[] SOAPProjects = app.API.SOAPGetProjects(account); // SOAP получить начальный список проектов
			List<ProjectData> oldSOAPProjects = app.API.SOAPGetProjectsList(account); // преобразованный SOAP получить начальный список проектов
			ProjectData existProject = oldSOAPProjects.Find(x => x.Name == project.Name);
			if (existProject != null)
			{ app.API.SOAPremoveProject(account, existProject);}

			oldSOAPProjects = app.API.SOAPGetProjectsList(account); // получить начальный список проектов
			app.API.SOAPaddProject(account, project);
			//System.Threading.Thread.Sleep(3000);

			// проверка

			List<ProjectData> newSOAPProjects = app.API.SOAPGetProjectsList(account);
			oldSOAPProjects.Add(project);
			oldSOAPProjects.Sort();
			newSOAPProjects.Sort();
			Assert.AreEqual(oldSOAPProjects, newSOAPProjects);
			Assert.AreEqual(oldSOAPProjects.Count, newSOAPProjects.Count);

		}


		//	[TestFixtureTearDown]


	}
}
