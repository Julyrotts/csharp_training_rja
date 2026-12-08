using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace mantis_tests
{
	public class RegistrationHelper : HelperBase
	{
	public	RegistrationHelper (ApplicationManager manager) : base(manager){ }

		public void Register(AccountData account)
		{
			OpenMainPage();
			OpenRegistrationForm();
			FillRegistrationForm(account);
			SubmitRegistration();
			String url=GetConfirmationUrl(account);
			FillPasswordForm(url, account);
			SubmitPasswordForm();

		}

		public String GetConfirmationUrl(AccountData account)
		{
			String message = manager.Mail.GetLastMail(account);
			Match match =  Regex.Match(message, @"http://\S*");
		return match.Value;
		}

		public void FillPasswordForm(String url, AccountData account)
		{
			driver.Url = url;
		//driver.FindElement(By.Name("realname")).SendKeys(account.Name);
			driver.FindElement(By.Name("password")).SendKeys(account.Password);
			driver.FindElement(By.Name("password_confirm")).SendKeys(account.Password);
			return;
		}
		public void SubmitPasswordForm()
		{
			driver.FindElement(By.CssSelector("button[type='submit']")).Click();
			return ;
		}

		public void OpenRegistrationForm() // было private
		{
			//manager.Driver.Url = "http://localhost/mantisbt-2.29.0/signup_page.php";
			//driver.FindElement(By.LinkText("Зарегистрировать новую учетную запись")).Click();
			driver.FindElement(By.CssSelector("a[href='signup_page.php']")).Click();


			// http://localhost/mantisbt-2.29.0/signup_page.php
		}

		public void SubmitRegistration()
		{
			driver.FindElement(By.CssSelector("input[value='Зарегистрироваться']")).Click(); 
		}

		public void FillRegistrationForm(AccountData account)
		{
			driver.FindElement(By.Name("username")).SendKeys(account.Name);
			driver.FindElement(By.Name("email")).SendKeys(account.Email);

		}

		public void OpenMainPage()
		{
			manager.Driver.Url = "http://localhost/mantisbt-2.29.0/login_page.php"; 
		}
	}
}
