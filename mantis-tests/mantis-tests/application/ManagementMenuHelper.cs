using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace mantis_tests
{
	public class ManagementMenuHelper : HelperBase
	{
		public ManagementMenuHelper(ApplicationManager manager) : base(manager) { }

		public void GoToProjectsOweview()
		{
			driver.FindElement(By.XPath($"//a[contains(@href, 'manage_proj_page.php')]"));
			driver.FindElement(By.LinkText("Проекты")).Click();
			//manager.Driver.Url = "http://localhost/mantisbt-2.29.0/login_page.php";
			System.Threading.Thread.Sleep(1000);
		}

		public void GoToOwerview()
		{
			System.Threading.Thread.Sleep(1000);
			//driver.FindElement(By.TagName("a[href='/mantisbt-2.29.0/manage_overview_page.php']")).Click();
			//driver.FindElement(By.XPath($"//a[contains(@href, 'manage_overview_page.php')]"));
			driver.FindElements(By.CssSelector("span.menu-text"))[6].Click();			
		}



	}
}
