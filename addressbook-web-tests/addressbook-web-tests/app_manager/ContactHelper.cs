using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using MySqlX.XDevAPI.Relational;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Input;
using OpenQA.Selenium.DevTools.V153.Network;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using static LinqToDB.Internal.Reflection.Methods.LinqToDB;

namespace WebAddressbookTests
{
	public class ContactHelper : HelperBase
	{
		public ContactHelper(ApplicationManager manager) : base(manager) { }

		public ContactHelper Create(ContactData contact)
		{
			AddNewContact();
			FillContactForm(contact);
			SubmitContactCreation();
			manager.Navigator.GoToContacts();

			return this;
		}
		public ContactHelper Remove(int p)
		{
			manager.Navigator.GoToContacts();
			SelectContact(p + 2);
			RemoveContact();
			//CloseAlert();
			manager.Navigator.GoToContacts(); ;

			return this;
		}
		public ContactHelper Remove(ContactData contact)
		{
			manager.Navigator.GoToContacts();
			SelectContact(contact.Id);
			RemoveContact();
			manager.Navigator.GoToContacts(); ;
			return this;
		}
		public ContactHelper Modify(int p, ContactData modContact)
		{
			manager.Navigator.GoToContacts();
			InitContactModification(p);
			ModifyInContact(modContact);
			SubmitContactModification();
			//CloseAlert();
			manager.Navigator.GoToContacts();

			return this;
		}

		public ContactHelper Modify(ContactData contact, ContactData modContact)
		{
			manager.Navigator.GoToContacts();
			InitContactModification(contact.Id);
			ModifyInContact(modContact);
			SubmitContactModification();
			//CloseAlert();
			manager.Navigator.GoToContacts();

			return this;
		}
		public ContactHelper InitContactModification(int index)
		{
			//driver.FindElement(By.XPath("//tr[" + index + "]/td[8]/a/img")).Click();
			driver.FindElements(By.Name("entry"))[index].FindElements(By.TagName("td"))[7].FindElement(By.TagName("a")).Click();
			return this;
		}
		public ContactHelper InitContactModification(string contactId)
		{
			string hrefPart = "edit.php?id="+ contactId;
			driver.FindElement(By.CssSelector("a[href*='" + hrefPart + "']")).Click();
			return this;		} 

		public ContactHelper SubmitContactModification()
		{
			driver.FindElement(By.Name("update")).Click();
			contactCache = null;
			return this;
		}

		public ContactHelper AddNewContact()
		{
			driver.FindElement(By.LinkText("add new")).Click();
			return this;

		}
		public ContactHelper ViewContactDetails(int index)
		{
			//driver.FindElement(By.XPath("//tr[" + index + "]/td[7]/a/img")).Click();
			driver.FindElements(By.Name("entry"))[index].FindElements(By.TagName("td"))[6].FindElement(By.TagName("a")).Click();
			return this;
		}

		public ContactHelper ViewContactDetails(string contactId)
		{
			string hrefPart = "view.php?id=" + contactId;
			driver.FindElement(By.CssSelector("a[href*='" + hrefPart + "']")).Click();


			return this;
		}

		public ContactHelper FillContactForm(ContactData contact)
		{
			Type(By.Name("firstname"), contact.Firstname);
			Type(By.Name("middlename"), contact.Middlename);
			Type(By.Name("lastname"), contact.Lastname);
			Type(By.Name("nickname"), contact.Nickname);
			Type(By.Name("title"), contact.Title);
			Type(By.Name("company"), contact.Company);
			Type(By.Name("address"), contact.Address);
			Type(By.Name("home"), contact.Home);
			Type(By.Name("mobile"), contact.Mobile);
			Type(By.Name("work"), contact.Work);
			Type(By.Name("email"), contact.Email);
			Type(By.Name("email2"), contact.Email2);
			Type(By.Name("email3"), contact.Email3);
			Type(By.Name("homepage"), contact.Homepage);
			Type(By.Name("address"), contact.Address);
			Type(By.Name("address"), contact.Address);
			driver.FindElement(By.Name("bday")).Click();
			new SelectElement(driver.FindElement(By.Name("bday"))).SelectByText(contact.Bday);
			driver.FindElement(By.Name("bmonth")).Click();
			new SelectElement(driver.FindElement(By.Name("bmonth"))).SelectByText(contact.Bmonth);
			driver.FindElement(By.Name("byear")).Click();
			driver.FindElement(By.Name("byear")).Clear();
			driver.FindElement(By.Name("byear")).SendKeys(contact.Byear);
			driver.FindElement(By.Name("aday")).Click();
			new SelectElement(driver.FindElement(By.Name("aday"))).SelectByText(contact.Aday);
			driver.FindElement(By.Name("amonth")).Click();
			new SelectElement(driver.FindElement(By.Name("amonth"))).SelectByText(contact.Amonth);
			driver.FindElement(By.Name("ayear")).Click();
			driver.FindElement(By.Name("ayear")).Clear();
			driver.FindElement(By.Name("ayear")).SendKeys(contact.Ayear);
			driver.FindElement(By.Name("new_group")).Click();
			driver.FindElement(By.Name("new_group")).SendKeys(contact.New_group);

			return this;
		}
		public ContactHelper ModifyInContact(ContactData contact)
		{
			Type(By.Name("firstname"), contact.Firstname);
			Type(By.Name("middlename"), contact.Middlename);
			Type(By.Name("lastname"), contact.Lastname);
			Type(By.Name("nickname"), contact.Nickname);
			Type(By.Name("title"), contact.Title);
			Type(By.Name("company"), contact.Company);
			Type(By.Name("address"), contact.Address);
			Type(By.Name("home"), contact.Home);
			Type(By.Name("mobile"), contact.Mobile);
			Type(By.Name("work"), contact.Work);
			Type(By.Name("email"), contact.Email);
			Type(By.Name("email2"), contact.Email2);
			Type(By.Name("email3"), contact.Email3);
			Type(By.Name("homepage"), contact.Homepage);
			/*Type(By.Name("bday"), contact.Bday);
			Type(By.Name("bmonth"), contact.Bmonth);
			Type(By.Name("byear"), contact.Byear);
			Type(By.Name("aday"), contact.Aday);
			Type(By.Name("amonth"), contact.Amonth);
			Type(By.Name("ayear"), contact.Ayear);*/

			// для выбора из выпадающих списков создать отдельный общий метод 

			driver.FindElement(By.Name("bday")).Click();
			new SelectElement(driver.FindElement(By.Name("bday"))).SelectByText(contact.Bday);
			driver.FindElement(By.Name("bmonth")).Click();
			new SelectElement(driver.FindElement(By.Name("bmonth"))).SelectByText(contact.Bmonth);
			driver.FindElement(By.Name("byear")).Click();
			driver.FindElement(By.Name("byear")).Clear();
			driver.FindElement(By.Name("byear")).SendKeys(contact.Byear);
			driver.FindElement(By.Name("aday")).Click();
			new SelectElement(driver.FindElement(By.Name("aday"))).SelectByText(contact.Aday);
			driver.FindElement(By.Name("amonth")).Click();
			new SelectElement(driver.FindElement(By.Name("amonth"))).SelectByText(contact.Amonth);
			driver.FindElement(By.Name("ayear")).Click();
			driver.FindElement(By.Name("ayear")).Clear();
			driver.FindElement(By.Name("ayear")).SendKeys(contact.Ayear);

			//driver.FindElement(By.Name("photo")).Click();					


			return this;
		}

		public ContactHelper SubmitContactCreation()
		{
			driver.FindElement(By.Name("submit")).Click();
			contactCache = null;
			return this;
		}
		public ContactHelper SelectContact(int index)
		{
			driver.FindElement(By.XPath("//table[@id='maintable']/tbody/tr[" + index + "]/td/input")).Click();
			return this;
		}

		public ContactHelper RemoveContact()
		{
			driver.FindElement(By.Name("delete")).Click();
			contactCache = null;
			return this;
		}
		

		public ContactHelper CloseAlert()
		{
			driver.SwitchTo().Alert().Accept();
			return this;
		}

		public ContactHelper IsNeedToContactCreate()  // необходимо ли создать контакт?

		{
			if (!IsContactCreated())  // если контактов нет 
			{
				ContactData newCont = new ContactData("надо имя", "надо фамилию");
				Create(newCont);  // создать хоть один контакт
				return this;
			}
			return this;
		}

		public bool IsContactCreated() // есть ли хоть одна группа да/нет?
		{
			manager.Navigator.GoToContacts();
			//return IsElementPresent(By.XPath("//tr[2]/td[8]/a/img"));
			return IsElementPresent(By.XPath("//table[@id='maintable']/tbody/tr[2]/td/input"));


		}

		public void AddContactToGroup(ContactData contact, GroupData group)  // добавить контакт в группу

		{
			manager.Navigator.GoToContacts();
			ClearGroupFilter();
			SelectContact(contact.Id);
			SelectGroupToAdd(group.Name);
			CommitAddingContactToGroup();
			new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => d.FindElements(By.CssSelector("div.msgbox")).Count>0);

			//return this;
		}

		public void DeleteContactFromGroup(ContactData contact, GroupData group)  // удалить контакт из группы

		{
			manager.Navigator.GoToContacts();
			ClearGroupFilter();
			SelectGroupInFilter(group.Name);
			SelectContact(contact.Id);			
			CommitDeletingContactFromGroup();
			new WebDriverWait(driver, TimeSpan.FromSeconds(10)).Until(d => d.FindElements(By.CssSelector("div.msgbox")).Count > 0);

			//return this;
		}

		public void SelectGroupInFilter(string groupName)
		{
			new SelectElement(driver.FindElement(By.Name("group"))).SelectByText(groupName);
		}

		public void CommitDeletingContactFromGroup()
		{
			driver.FindElement(By.Name("remove")).Click();
		}
		public void CommitAddingContactToGroup()
		{
			driver.FindElement(By.Name("add")).Click();
		}

		public void SelectGroupToAdd(string name)
		{
			new SelectElement(driver.FindElement(By.Name("to_group"))).SelectByText(name);
		}

		public void SelectContact(string contactId)
		{
			driver.FindElement(By.Id(contactId)).Click();
		
		}
		public void ClearGroupFilter()
		{
			new SelectElement(driver.FindElement(By.Name("group"))).SelectByText("[all]");
		}

		private List<ContactData> contactCache = null;
		public List<ContactData> GetContactList()
		{
			if (contactCache == null)
			{
				contactCache = new List<ContactData>();
				manager.Navigator.GoToContacts();
				ICollection<IWebElement> elementsFirstname = driver.FindElements(By.CssSelector("tr[name=\"entry\"]>td:nth-child(3)"));  // находит столбец с именами
				ICollection<IWebElement> elementsLastname = driver.FindElements(By.CssSelector("tr[name=\"entry\"]>td:nth-child(2)")); // находит столбец с фамилиями
				ICollection<IWebElement> elements = driver.FindElements(By.CssSelector("tr[name=\"entry\"]")); // находит всю строку

				//foreach (IWebElement elementF in elementsFirstname)

				foreach (IWebElement elementF in elementsFirstname)
				{

					contactCache.Add(new ContactData(elementF.Text, elementF.Text));

				}
				int i = 0;
				foreach (IWebElement elementL in elementsLastname)
				{
					contactCache[i].Lastname = elementL.Text;
					i++;
					//contacts.Add(new ContactData(elementL.Text, elementL.Text));

				}
			}
			return new List<ContactData>(contactCache);

		}


		public int GetContactsCount()  // сколько элементов в списке

		{
			return driver.FindElements(By.CssSelector("tr[name=\"entry\"]")).Count;
		}
				
		


		public ContactData GetContactInformationFromTable(int index)
		{
			manager.Navigator.GoToContacts();

			IList<IWebElement> cells =
			driver.FindElements(By.Name("entry"))[index].FindElements(By.TagName("td"));

			string lastname = cells[1].Text;
			string firstname = cells[2].Text;
			string address = cells[3].Text;

			string allPhones = cells[5].Text;
			string allEmails = cells[4].Text;
			return new ContactData(firstname, lastname)
			{
				Address = address,
				AllPhones = allPhones,
				AllEmails = allEmails,
			};

		}

		public ContactData GetContactInformationFromTable(string contactId)
		{
			manager.Navigator.GoToContacts();

			ICollection<IWebElement> elements = driver.FindElements(By.Name("selected[]")); // находит все чекбоксы		
			//ICollection<IWebElement> rows = elements.FindAll(g => g.GetContacts() != null); // 
			int i = 0;
			int row = 0;
			foreach (IWebElement element in elements)
			{

				string target_row = element.GetAttribute("value");
				//if (element.GetAttribute("value") == contactId) // найти номер строки с нужным контактом по id
				if (target_row == contactId)
				{
					row=i;					
				}
				//contactCache[i].Lastname = element.Text;
				i++;
				//contacts.Add(new ContactData(elementL.Text, elementL.Text));

			}


			IList<IWebElement> cells =
			driver.FindElements(By.Name("entry"))[row].FindElements(By.TagName("td"));

			string lastname = cells[1].Text;
			string firstname = cells[2].Text;
			string address = cells[3].Text;

			string allPhones = cells[5].Text;
			string allEmails = cells[4].Text;
			return new ContactData(firstname, lastname)
			{
				Address = address,
				AllPhones = allPhones,
				AllEmails = allEmails,
			};

		}

		public ContactData GetContactInformationFromEditForm(int index)
		{
			manager.Navigator.GoToContacts();
			InitContactModification(0);
			string firstname = driver.FindElement(By.Name("firstname")).GetAttribute("value");
			string lastname = driver.FindElement(By.Name("lastname")).GetAttribute("value");
			string address = driver.FindElement(By.Name("address")).GetAttribute("value");

			string homePhone = driver.FindElement(By.Name("home")).GetAttribute("value");
			string mobilePhone = driver.FindElement(By.Name("mobile")).GetAttribute("value");
			string workPhone = driver.FindElement(By.Name("work")).GetAttribute("value");

			string email1 = driver.FindElement(By.Name("email")).GetAttribute("value");
			string email2 = driver.FindElement(By.Name("email2")).GetAttribute("value");
			string email3 = driver.FindElement(By.Name("email3")).GetAttribute("value");

			return new ContactData(firstname, lastname)
			{
				Address = address,
				Home = homePhone,
				Mobile = mobilePhone,
				Work = workPhone,
				Email = email1,
				Email2 = email2,
				Email3 = email3

			};

		}

		public ContactData GetContactInformationFromEditForm(string contactId)
		{
			manager.Navigator.GoToContacts();
			InitContactModification(contactId);
			string firstname = driver.FindElement(By.Name("firstname")).GetAttribute("value");
			string lastname = driver.FindElement(By.Name("lastname")).GetAttribute("value");
			string address = driver.FindElement(By.Name("address")).GetAttribute("value");

			string homePhone = driver.FindElement(By.Name("home")).GetAttribute("value");
			string mobilePhone = driver.FindElement(By.Name("mobile")).GetAttribute("value");
			string workPhone = driver.FindElement(By.Name("work")).GetAttribute("value");

			string email1 = driver.FindElement(By.Name("email")).GetAttribute("value");
			string email2 = driver.FindElement(By.Name("email2")).GetAttribute("value");
			string email3 = driver.FindElement(By.Name("email3")).GetAttribute("value");

			return new ContactData(firstname, lastname)
			{
				Address = address,
				Home = homePhone,
				Mobile = mobilePhone,
				Work = workPhone,
				Email = email1,
				Email2 = email2,
				Email3 = email3

			};

		}

		public int GetNumberOfSearchResults()
		{
			manager.Navigator.GoToContacts();
			string numberText=driver.FindElement(By.TagName("label")).Text;

			Match m = new Regex(@"\d+").Match(numberText);
			return Int32.Parse(m.Value);
		}

		public ContactData GetContactInformationFromDetails(string contactId)
		{
			manager.Navigator.GoToContacts();
			ViewContactDetails(contactId);

			string fio = driver.FindElement(By.CssSelector("div#content b")).Text; // отдельно ФИО
						

			string contactDetails = driver.FindElement(By.CssSelector("div#content")).Text; // все, что есть в контенте
			
			string formatContactDetails = FormatContactDetails(contactDetails); // отфроматировать

			return new ContactData(null, null)
			{
				FIO = fio,
				ContactDetails = formatContactDetails

			};
		}

		public string FormatContactDetails(string details) // форматирование деталей, сразу полученных из блока контент
		{

			//string formatContactDetails = Regex.Replace(details, @"\r\n", "");
			string formatContactDetails = details;


			Match age = new Regex(@"Birth").Match(formatContactDetails); // найти, есть ли данные по ДР (возраст)
			if (age.Success) // совпадения
			{
				// отрезать все, что после ДР
				
				string indexByear = "Birth";
				int position = formatContactDetails.IndexOf(indexByear);
				// найти часть строки с датами
				string secondContactDetails = formatContactDetails.Substring(position); 
				// почистить отдельно хвост
				secondContactDetails = Regex.Replace(secondContactDetails, @"\(.*?\)", "").Replace(@".", ""); // убрать все в скобках и точки

				// выделить отдельно начало
				//string firstContactDetails = Regex.Replace(formatContactDetails, @"Birth.*", "");
				string firstContactDetails = formatContactDetails.Substring(0, position);

				// слепить все вместе
				formatContactDetails = firstContactDetails + secondContactDetails;
			}
			else { 

			Match ann = new Regex(@"Anni").Match(formatContactDetails); // найти, есть ли данные по юбилею (годы)
				if (ann.Success)
			{
					// отрезать все, что после Юбилея
					string indexAnni = "Anni";
					int position = formatContactDetails.IndexOf(indexAnni);
					string secondContactDetails = formatContactDetails.Substring(position);
					// почистить отдельно хвост
					secondContactDetails = Regex.Replace(secondContactDetails, @"\(.*?\)", "").Replace(@".", ""); // убрать все в скобках и точки

					// выделить отдельно начало
					string firstContactDetails = Regex.Replace(formatContactDetails, @"Anni.*", "");
					// слепить все вместе
					formatContactDetails = firstContactDetails + secondContactDetails;
				}

		}
			
			formatContactDetails = (formatContactDetails.Replace("H:", "").Replace("M:", "").Replace("W:", "").
						Replace("Homepage:", "")).Trim();
			

			return formatContactDetails; }

			public ContactData GetFullInformationFromEditForm(string contactId)
		{
			manager.Navigator.GoToContacts();
			InitContactModification(contactId);
			string firstname = driver.FindElement(By.Name("firstname")).GetAttribute("value");
			string lastname = driver.FindElement(By.Name("lastname")).GetAttribute("value");
			string middlename = driver.FindElement(By.Name("middlename")).GetAttribute("value");
			string nickname = driver.FindElement(By.Name("nickname")).GetAttribute("value");

			string address = driver.FindElement(By.Name("address")).GetAttribute("value");
			string company = driver.FindElement(By.Name("company")).GetAttribute("value");
			string title = driver.FindElement(By.Name("title")).GetAttribute("value");
			

			string homePhone = driver.FindElement(By.Name("home")).GetAttribute("value");
			string mobilePhone = driver.FindElement(By.Name("mobile")).GetAttribute("value");
			string workPhone = driver.FindElement(By.Name("work")).GetAttribute("value");

			string email1 = driver.FindElement(By.Name("email")).GetAttribute("value");
			string email2 = driver.FindElement(By.Name("email2")).GetAttribute("value");
			string email3 = driver.FindElement(By.Name("email3")).GetAttribute("value");

			string homepage = driver.FindElement(By.Name("homepage")).GetAttribute("value");

			string bDay = driver.FindElement(By.Name("bday")).GetAttribute("value");
			string bMonth =	driver.FindElement(By.Name("bmonth")).GetAttribute("value");
			string bYear = driver.FindElement(By.Name("byear")).GetAttribute("value");
			string aDay = driver.FindElement(By.Name("aday")).GetAttribute("value");
			string aMonth = driver.FindElement(By.Name("amonth")).GetAttribute("value");
			string aYear = driver.FindElement(By.Name("ayear")).GetAttribute("value");
			
			return new ContactData(firstname, lastname)
			{
				Middlename= middlename,
				Nickname =nickname,
			    Company=company,
				Address = address,
				Title=title,
				Home = homePhone,
				Mobile = mobilePhone,
				Work = workPhone,
				Email = email1,
				Email2 = email2,
				Email3 = email3,

				Homepage=homepage,
				Bday = bDay,
				Bmonth=bMonth,
				Byear=bYear,
				Aday=aDay,
				Amonth=aMonth,
				Ayear=aYear

			};

		}


		public ContactData GetNotFormatContactInformationFromDetails(string contactId)
		{
			manager.Navigator.GoToContacts();
			ViewContactDetails(contactId);

			string fio = driver.FindElement(By.CssSelector("div#content b")).Text; // отдельно ФИО


			string contactDetails = driver.FindElement(By.CssSelector("div#content")).Text; // все, что есть в контенте

			return new ContactData(null, null)
			{
				FIO = fio,
				ContactDetails = contactDetails

			};
		}

		public ContactData GetFreeContact ()
		{// пройти по списку и найти есть ли свободный контакт	не в группе
		List<ContactData> contacts = ContactData.GetAll(); //.Except(oldGroupContacts);	
		ContactData contact = null;	
		bool fit = false;
			foreach (ContactData cont in contacts)
			{
				int isContactFree = cont.GetGroups().Count;
				//GroupData isContactFree = contact.GetGroups(); //.Count;
				if (isContactFree==0)
				{ fit = true; }
				if (fit == true) 
				{contact= cont;
				break; }
			}
			return contact;
			}

	}
}
