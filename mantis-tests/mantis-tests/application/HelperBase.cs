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
	public class HelperBase
	{
		protected ApplicationManager manager;
		protected IWebDriver driver;
		public HelperBase (ApplicationManager manager)
		{ 
		this.manager=manager;
		this.driver= manager.Driver;
		}
		public void Type(By locator, string text) //напечатать что-то в поле
		{
			if (text != null)
			{
				driver.FindElement(locator).Click();
				driver.FindElement(locator).Clear();
				driver.FindElement(locator).SendKeys(text);
			}
		}
		public bool IsElementPresent(By by)
		{
			try
			{
				driver.FindElement(by);
				return true;
			}
			catch (NoSuchElementException)
			{
				return false;
			}
		}

		public void ClickSubmit() // кнопка везде одинаковая
		{
			driver.FindElement(By.CssSelector("input[type='submit']")).Click();
		}
		public void OpenMainPage() // общее действие
		{
			manager.Driver.Url = "http://localhost/mantisbt-2.29.0/login_page.php";
		}



	}
}
