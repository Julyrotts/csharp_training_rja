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
	public class API_Helper : HelperBase
	{
		public API_Helper(ApplicationManager manager) : base(manager) {}

		public void CreateNewIssue(AccountData account, ProjectData bugProject,IssueData issueData)
		{
			Mantis.MantisConnectPortTypeClient client = new Mantis.MantisConnectPortTypeClient();
			Mantis.IssueData issue = new Mantis.IssueData();
			issue.summary = issueData.Summary;
			issue.category = issueData.Category;
			issue.description = issueData.Description;
			issue.project = new Mantis.ObjectRef(); 
			issue.project.id= bugProject.Id;
			client.mc_issue_add(account.Name, account.Password, issue);

		}


	}
}
