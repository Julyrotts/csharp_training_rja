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
	public class LoginHelper : HelperBase
	{
		public LoginHelper(ApplicationManager manager) : base(manager) { }

		/*public void Login(AccountData account)
		{
			OpenMainPage();
			driver.FindElement(By.Name("username")).SendKeys(account.Name);
			ClickSubmit();
			driver.FindElement(By.Name("password")).SendKeys(account.Password);
			ClickSubmit();
			return;
		} */

		public void Login(AccountData account)
		{

			if (IsLoggedIn())
			{

				if (IsLoggedIn(account))
				{ return; }
				Logout();

			}
			OpenMainPage();
			driver.FindElement(By.Name("username")).SendKeys(account.Name);
			ClickSubmit();
			driver.FindElement(By.Name("password")).SendKeys(account.Password);
			ClickSubmit();			
		}

		public void Logout()
		{
			if (IsLoggedIn())
			{
				driver.FindElement(By.CssSelector("span.user-info")).Click();
				driver.FindElement(By.XPath($"//a[contains(@href, 'logout_page.php')]")).Click();
				//driver.FindElement(By.LinkText("Logout")).Click();
				}
		}
		public bool IsLoggedIn()
		{
			return IsElementPresent(By.CssSelector("span.user-info"));
		}
		public bool IsLoggedIn(AccountData account)
		{
			return IsLoggedIn()
			&& GetLoggedUserName() == account.Name;
			// && driver.FindElement(By.Name("logout")).FindElement(By.TagName("b")).Text
			// == System.String.Format("(${0})", account.Username);
		}

		public String GetLoggedUserName()
		{
			String loggedUser = driver.FindElement(By.CssSelector("span.user-info")).Text;
		return loggedUser;

		}

	}
}