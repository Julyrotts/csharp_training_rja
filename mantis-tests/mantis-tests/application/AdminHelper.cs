using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using SimpleBrowser.WebDriver;


namespace mantis_tests
{
	public class AdminHelper : HelperBase
	{
		private String baseURL;	
	public AdminHelper(ApplicationManager manager, String baseURL) : base(manager) 
		{ this.baseURL = baseURL; }
		public List<AccountData> GetAllAccounts()
		{
			List<AccountData> accounts = new List<AccountData>();
			IWebDriver driver = OpenAppAndLogin();
			driver.Url = baseURL + "/manage_user_page.php";
			IList<IWebElement> rows = driver.FindElements(By.CssSelector(".table > tbody:nth-child(2) > tr"));
			foreach (IWebElement row in rows)
			{				
				IWebElement link = row.FindElement(By.TagName("a"));
				String name = link.Text;
				String href = link.GetAttribute("href");
				Match m = Regex.Match(href, @"\d+$");
				String id = m.Value;

				accounts.Add(new AccountData { Name=name, Id=id });
			}

			return accounts;
		}

		public String CleanUpId(String href)
		{
			return href.Replace(" ", "").Replace("manage_user_edit_page.php?user_id=", "").Trim();
			//return id;
		}

		public void DeleteAccount (AccountData account)
		{
			IWebDriver driver = OpenAppAndLogin();
			driver.Url = baseURL + "/manage_user_edit_page.php?user_id="+account.Id;
			//driver.FindElements(By.TagName("button"))[3].Click();
			//driver.FindElement(By.XPath($"//button[contains(text(), 'Удалить учётную запись')]")).Click();
			driver.FindElement(By.CssSelector("button:contains('Удалить учётную запись')")).Click();
			ClickSubmit();
		}
		public IWebDriver OpenAppAndLogin()
		{
			IWebDriver driver = new FirefoxDriver(); // new SimpleBrowserDriver();
			driver.Url = baseURL + "/login_page.php";
			//driver.FindElement(By.CssSelector("a[href='signup_page.php']")).Click();
			driver.FindElement(By.Name("username")).SendKeys("administrator");
			driver.FindElement(By.CssSelector("input[type='submit']")).Click();
			//ClickSubmit();
			driver.FindElement(By.Name("password")).SendKeys("root");
			driver.FindElement(By.CssSelector("input[type='submit']")).Click();
			//ClickSubmit();
			return driver;

		}


	}
}
