using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using System.Linq;
using Newtonsoft.Json;
using Excel = Microsoft.Office.Interop.Excel;
using NUnit.Framework;
using LinqToDB;

namespace WebAddressbookTests
{
	[TestFixture]
	public class AddingContactToGroupTests : AuthTestBase
	{


		[Test]
		public void AddingContactToGroup()
	{

			// если надо контакт, создаем
			app.Contact.IsNeedToContactCreate();
			// если надо группу, создаем
			app.Groups.IsNeedToGroupCreate();			
			GroupData group = GroupData.GetAll()[0];
		   List<ContactData> oldGroupContacts = group.GetContacts(); // получить начальный список контактов в группе
			ContactData contact = null;
			// пройти по списку и найти есть ли свободный контакт	
			List<ContactData> contacts = ContactData.GetAll(); //.Except(oldGroupContacts);		
			bool fit = false;
			List<GroupData> cd = contacts[0].GetGroups();
			foreach (ContactData cont in contacts)
			{
				int isContactFree = cont.GetGroups().Count;
				//GroupData isContactFree = contact.GetGroups(); //.Count;
				if (isContactFree==0)
			{ fit = true; }
				if (fit == true) 
				{
				contact= cont;
				break; }
			}
			if (fit == false)
			{
				ContactData newCont = new ContactData("надо имя", "надо фамилию");
				app.Contact.Create(newCont);
				contact = newCont; 
				}

			//ContactData contact = ContactData.GetAll().Except(oldGroupContacts).First();

			// actions
			app.Contact.AddContactToGroup(contact, group);

		List<ContactData> newGroupContacts = group.GetContacts(); // получить новый список контактов в группе

			oldGroupContacts.Add(contact);
			oldGroupContacts.Sort();
			newGroupContacts.Sort();

			Assert.AreEqual(oldGroupContacts, newGroupContacts);
			//Assert.AreEqual(oldContacts.Count, newContacts.Count);

		}


	}
}
