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
	public class AddNewIssue : TestBase
	{
		[Test]
		public void AddNewIssueTest()
		{
		AccountData account = new AccountData()
		{
			Name = "Administrator",
			Password = "root",
		};		

			//List<ProjectData> bugProjects = app.Project.GetProjectsList(); // получить начальный список проектов
			//ProjectData bugProject = bugProjects[0];
			ProjectData bugProject = new ProjectData() { Id = "2" };
			IssueData issueData = new IssueData()
			{
				Summary = "some short text",
				Category = "General",
				Description = "some long text"
				//Project = bugProject.Id
			};


			app.API.CreateNewIssue(account, bugProject, issueData);



		}
	}
}
