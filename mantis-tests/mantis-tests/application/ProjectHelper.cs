using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace mantis_tests
{
	public class ProjectHelper : HelperBase
	{
		public ProjectHelper(ApplicationManager manager) : base(manager) { }

		public void AddNew(ProjectData project)
		{
			//OpenMainPage();
			manager.Menu.GoToOwerview();
			manager.Menu.GoToProjectsOweview();
			CreateButton();
			FillNewProjectForm(project);
			ClickSubmit();
			projectCache = null;
		}

		public void Remove(ProjectData project)
		{
			//OpenMainPage();
			manager.Menu.GoToOwerview();
			manager.Menu.GoToProjectsOweview();
			IntoProject(project);
			ClickRemove();
			ClickSubmit();
			projectCache = null;
		}

		public void CreateButton()
		{
			driver.FindElement(By.XPath("//button[contains(text(), 'Создать новый проект')]")).Click();
		}
		public void ClickRemove()
		{
			driver.FindElement(By.XPath("//button[contains(text(), 'Удалить проект')]")).Click();
		}

		public void IntoProject(ProjectData project)
		{
			driver.FindElements(By.TagName("tbody"))[0].FindElement(By.LinkText(project.Name)).Click();
		}

		public void FillNewProjectForm(ProjectData project)
		{
			driver.FindElement(By.Name("name")).SendKeys(project.Name);
			//driver.FindElement(By.Name("view_state")).SendKeys(project.View_state);
			driver.FindElement(By.Name("description")).SendKeys(project.Description);

		}

		private List<ProjectData> projectCache = null;
		public List<ProjectData> GetProjectsList()
		{
			if (projectCache == null)
			{
				projectCache = new List<ProjectData>();
				manager.Menu.GoToOwerview();
				manager.Menu.GoToProjectsOweview();			

			IList<IWebElement> rows =
			driver.FindElements(By.TagName("tbody"))[0].FindElements(By.TagName("tr"));
				foreach (IWebElement row in rows)
				{
					IList<IWebElement> cells =
				driver.FindElements(By.TagName("td"));
					
					String name = row.FindElements(By.TagName("td"))[0].Text;
					String id = row.FindElements(By.TagName("td"))[0].FindElement(By.TagName("a")).GetAttribute("href");
						
						projectCache.Add(new ProjectData(name)
						{ Id = CleanUpId(id) });						
				}
			}
			return new List<ProjectData>(projectCache);
		}


		/*public List<ProjectData> SOAPGetProjectsList()
		{
			List<ProjectData> projectList = new List<ProjectData>();

			mc_projects_get_user_accessible
			Mantis.MantisConnectPortTypeClient project = new Mantis.MantisConnectPortTypeClient();
			Mantis.IssueData issue = new Mantis.IssueData();
			issue.summary = issueData.Summary;
			issue.category = issueData.Category;
			issue.description = issueData.Description;
			issue.project = new Mantis.ObjectRef();
			issue.project.id = bugProject.Id;
			client.mc_issue_add(account.Name, account.Password, issue);

			IList<IWebElement> rows =
				driver.FindElements(By.TagName("tbody"))[0].FindElements(By.TagName("tr"));
				foreach (IWebElement row in rows)
				{
					IList<IWebElement> cells =
				driver.FindElements(By.TagName("td"));

					String name = row.FindElements(By.TagName("td"))[0].Text;
					String id = row.FindElements(By.TagName("td"))[0].FindElement(By.TagName("a")).GetAttribute("href");

					projectCache.Add(new ProjectData(name)
					{ Id = CleanUpId(id) });
				}	
			return projectList;
		} */




		String CleanUpId(String id)
		{
			return id.Replace(" ", "").Replace("http://localhost/mantisbt-2.29.0/manage_proj_edit_page.php?project_id=", "").Trim();
			//return id;
		}	


	}
}