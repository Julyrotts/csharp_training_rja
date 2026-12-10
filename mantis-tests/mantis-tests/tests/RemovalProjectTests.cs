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
			SetupLogin();
			System.Threading.Thread.Sleep(1000);
			// подготовка
			// если надо, создаем
			if (app.Project.GetProjectsList().Count ==0)
			{
				ProjectData project = new ProjectData()
				{
					Name = "Project" + DateTime.Now,
					Description = GenerateRandomString(10)
				};
				app.Project.AddNew(project);
			}
			//действие		
						
			List<ProjectData> oldProjects = app.Project.GetProjectsList(); // получить начальный список проектов
			ProjectData toBeRemoved = oldProjects[0];
			app.Project.Remove(toBeRemoved);
			
			//System.Threading.Thread.Sleep(3000);

			// проверка

			List<ProjectData> newProjects = app.Project.GetProjectsList();
			oldProjects.RemoveAt(0);
			oldProjects.Sort();
			newProjects.Sort();
			Assert.AreEqual(oldProjects, newProjects);
			Assert.AreEqual(oldProjects.Count, newProjects.Count);
		}

		//	[TestFixtureTearDown]


	}
}