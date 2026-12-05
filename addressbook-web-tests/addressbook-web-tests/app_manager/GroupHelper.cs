using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;

namespace WebAddressbookTests
{
	public class GroupHelper : HelperBase
	{
			public GroupHelper(ApplicationManager manager) : base(manager) {	}
		
			public GroupHelper Create(GroupData group)
			{
			manager.Navigator.GoToGroupsPage();
			InitGroupCreation();
			FillGroupForm(group);
			SubmitGroupCreation();
			ReturnToGroupsPage();

			return this;
			}
			public GroupHelper Remove (int p)
			{
			manager.Navigator.GoToGroupsPage();
			SelectGroup(p);
			RemoveGroup();
			ReturnToGroupsPage();

			return this;
		}

		public GroupHelper Remove(GroupData group)
		{
			manager.Navigator.GoToGroupsPage();
			SelectGroup(group.Id);
			RemoveGroup();
			ReturnToGroupsPage();

			return this;
		}


		public GroupHelper Modify(int p, GroupData newData)
		{
			manager.Navigator.GoToGroupsPage();
			/*if (! IsGroupCreated())
			{	GroupData newgroup = new GroupData("group1");
				Create(newgroup);
			return this; } */
			SelectGroup(p);
			InitGroupModification();
			FillGroupForm(newData);
			SubmitGroupModification();
			ReturnToGroupsPage();

			return this;
		}

		public GroupHelper Modify(GroupData group, GroupData newData)
		{
			manager.Navigator.GoToGroupsPage();
			SelectGroup(group.Id);
			InitGroupModification();
			FillGroupForm(newData);
			SubmitGroupModification();
			ReturnToGroupsPage();

			return this;
		}

		public GroupHelper InitGroupModification()
		{
			driver.FindElement(By.Name("edit")).Click();
			return this;
		}
		public GroupHelper SubmitGroupModification()
		{
			driver.FindElement(By.Name("update")).Click();
			groupCache = null;
			return this;
		}

		public GroupHelper InitGroupCreation()
		{
			driver.FindElement(By.Name("new")).Click();
			return this;
		}
		public GroupHelper SelectGroup(int index)
		{
			driver.FindElement(By.XPath("//div[@id='content']/form/span[" + (index+1) + "]/input")).Click();
			return this;
			}
		public GroupHelper SelectGroup(string id)
		{
			driver.FindElement(By.XPath("(//input[@name='selected[]' and @value='"+id+"'])")).Click();
			return this;
		}
		public GroupHelper RemoveGroup()
		{
			driver.FindElement(By.Name("delete")).Click();
			groupCache = null;
			return this;
		}

		public GroupHelper SubmitGroupCreation()
		{
			driver.FindElement(By.Name("submit")).Click();
			groupCache = null;
			return this;
		}

		public GroupHelper FillGroupForm(GroupData group)
		{
			Type(By.Name("group_name"), group.Name);
			Type(By.Name("group_header"), group.Header);
			Type(By.Name("group_footer"), group.Footer);
			
			return this;
		}
			

		public GroupHelper ReturnToGroupsPage()
		{
			driver.FindElement(By.LinkText("group page")).Click();
			return this;
		}


		public GroupHelper IsNeedToGroupCreate()  // необходимо ли создать группу?

		{
			//manager.Navigator.GoToGroupsPage();
			if (! IsGroupCreated())  // если группы нет ни одной
			{	GroupData newgroup = new GroupData("need_group");
				Create(newgroup);  // создать хоть одну группу
			return this;  }
			return this;
		}

		public bool IsGroupCreated () // есть ли хоть одна группа да/нет?
		{
			manager.Navigator.GoToGroupsPage();
			return driver.Url == manager.Navigator.baseURL + "/addressbook/group.php"
			&& IsElementPresent(By.XPath("//div[@id='content']/form/span[1]/input"));
			//Create(GroupData group);
		}

		private List<GroupData> groupCache =null;
		public List<GroupData> GetGroupList()
		{
		if  (groupCache == null)
		{  groupCache = new List<GroupData>();
				//List<GroupData> groupCache = new List<GroupData>();
				manager.Navigator.GoToGroupsPage();
				ICollection<IWebElement> elements = driver.FindElements(By.CssSelector("span.group"));
				foreach (IWebElement element in elements)
				{
					groupCache.Add(new GroupData(element.Text)
					{ Id = element.FindElement(By.TagName("input")).GetAttribute("value") });
				}
		}					
			return new List<GroupData>(groupCache);			
		}

		public int GetGroupCount()  // сколько элементов в списке
		{	return driver.FindElements(By.CssSelector("span.group")).Count;	}
		public GroupData GetGroupWhithContacts()
		{
			GroupData group = null;
			List<GroupData> groups = GroupData.GetAll();
			bool fit = false;
			foreach (GroupData gr in groups)				
			{
				int isGroupFree = gr.GetContacts().Count;
				if (isGroupFree != 0)
				{ fit = true; }
				if (fit == true)
				{
					group = gr;
					break;
				}
			}
			return group;
		}
	}

}
