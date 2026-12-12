using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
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
		public List<ProjectData> SOAPGetProjectsList(AccountData account)
		{
			//List<ProjectData> projectList = new List<ProjectData>();

			//mc_projects_get_user_accessible
			Mantis.MantisConnectPortTypeClient projects = new Mantis.MantisConnectPortTypeClient();
			Mantis.ProjectData[] SOAPprojectList = null;
			List<ProjectData> projectList = new List<ProjectData>(); ;
			SOAPprojectList = projects.mc_projects_get_user_accessible(account.Name, account.Password);
			foreach (Mantis.ProjectData soappr in SOAPprojectList)
			{
				projectList.Add(new ProjectData(soappr.name) { Id = soappr.id });
				//soappr.name = row.FindElements(By.TagName("td"))[0].Text;
				//String id = row.FindElements(By.TagName("td"))[0].FindElement(By.TagName("a")).GetAttribute("href");

				//projectCache.Add(new ProjectData(name)
				//{ Id = CleanUpId(id) });
			}
			return projectList;
		}

		public Mantis.ProjectData[] SOAPGetProjects(AccountData account)
		{
			//mc_projects_get_user_accessible
			Mantis.MantisConnectPortTypeClient projects = new Mantis.MantisConnectPortTypeClient();
			Mantis.ProjectData[] SOAPprojects = null;
			//List<ProjectData> projectList = new List<ProjectData>(); ;
			SOAPprojects = projects.mc_projects_get_user_accessible(account.Name, account.Password);
			return SOAPprojects;
		}
		// mc_project_delete
		public void SOAPremoveProject(AccountData account, ProjectData project)
		{
			Mantis.MantisConnectPortTypeClient soapProject = new Mantis.MantisConnectPortTypeClient();
			Mantis.ProjectData toRemoveProject = new Mantis.ProjectData();
			//toRemoveProject.project_id = project.IntId;	
			String project_id = project.Id;				
			soapProject.mc_project_delete(account.Name, account.Password, project_id);

		}
		
		public void SOAPaddProject(AccountData account, ProjectData project)
		{
			Mantis.MantisConnectPortTypeClient soapProject = new Mantis.MantisConnectPortTypeClient();
			Mantis.ProjectData newProject = new Mantis.ProjectData();
			newProject.name = project.Name;
			newProject.description = project.Description;

			soapProject.mc_project_add(account.Name, account.Password, newProject);

		}

	}
}
