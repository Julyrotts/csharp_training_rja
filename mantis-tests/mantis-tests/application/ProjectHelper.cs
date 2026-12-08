using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace mantis_tests
{
	public class ProjectHelper : HelperBase
	{
		public ProjectHelper(ApplicationManager manager) : base(manager) { }


		public void GoToProjectsOweview()
		{
			driver.FindElement(By.XPath($"//a[contains(@href, 'manage_proj_page.php')]"));
			driver.FindElement(By.LinkText("Проекты")).Click();
			//manager.Driver.Url = "http://localhost/mantisbt-2.29.0/login_page.php";
		}

		public void GoToOweview()
		{
			//driver.FindElement(By.CssSelector("a[href='/mantisbt-2.29.0/manage_overview_page.php']")).Click();
			driver.FindElement(By.LinkText("Управление")).Click();
			//manager.Driver.Url = "http://localhost/mantisbt-2.29.0/login_page.php";
		}
		public void CreateButton()
		{
			driver.FindElement(By.XPath("//button[contains(text(), 'Создать новый проект')]")).Click();
		}

		public void FillNewProjectForm(ProjectData project)
		{
			driver.FindElement(By.Name("name")).SendKeys(project.Name);
			//driver.FindElement(By.Name("view_state")).SendKeys(project.View_state);
			driver.FindElement(By.Name("description")).SendKeys(project.Description);

		}

	}
}