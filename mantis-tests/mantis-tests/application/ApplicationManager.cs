using System;
using System.Collections.Generic;
using System.Diagnostics.PerformanceData;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace   mantis_tests

{
	public class ApplicationManager
	{
		protected IWebDriver driver;
		protected bool acceptNextAlert = true;
		protected string baseURL;		

		//protected RegistrationHelper Registration;

		private static ThreadLocal<ApplicationManager> app = new ThreadLocal<ApplicationManager>();

		private ApplicationManager() // инициализация полей, которые перечислены выше
		{
			driver = new FirefoxDriver();
			baseURL = "http://localhost/mantisbt-2.29.0";
			Registration = new RegistrationHelper(this);
			FTP = new FtpHelper(this);
			James = new JamesHelper(this);
			Mail = new MailHelper(this);
			Project = new ProjectHelper(this);
			Login = new LoginHelper(this);
			Menu = new ManagementMenuHelper(this);
			Admin = new AdminHelper(this, baseURL);
			API = new API_Helper(this);
		}


		// синглитон
		public static ApplicationManager GetInstance()
		{
			if (!app.IsValueCreated)
			{
				ApplicationManager newInstance = new ApplicationManager();
				//newInstance.Navigator.GoToHomePage();
				newInstance.driver.Url = newInstance.baseURL + "/login_page.php";
				app.Value = newInstance;

			}
			return app.Value;
		}
		// блок конструкторов, чтобы методы хелперов были видны тестам, т.к. менеджер их перегородил 
		public IWebDriver Driver { get { return driver; } }
		public RegistrationHelper Registration { get; set; }
		public FtpHelper FTP { get; set; }
		public JamesHelper James { get; set; }
		public MailHelper Mail { get; set; }
		public ProjectHelper Project { get; set; }
		public LoginHelper Login { get; set; }
		public ManagementMenuHelper Menu { get; set; }
		public AdminHelper Admin { get; set; }
		public API_Helper API { get; set; }

		/*public void ClickSubmit()
		{
			driver.FindElement(By.CssSelector("button[type='submit']")).Click();
		}
		public void OpenMainPage()
		{
			Driver.Url = "http://localhost/mantisbt-2.29.0/login_page.php";
		}*/

		// деструктор
		~ApplicationManager()
		{
			try
			{
				driver.Quit();
			}
			catch (Exception)
			{
				// Ignore errors if unable to close the browser
			}
		}

	}
}
