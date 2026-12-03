using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using TestStack.White;

namespace addressbook_tests_white
{
	[TestFixture]
	public class ContactCreationTests : TestBase
	{		
		[Test]
		public void ContactCreationTest()
		{


			List<ContactData> oldContacts = app.Contact.GetContactList(); // получить начальный список контактов

			ContactData newContact = new ContactData()
			{ Firstname = "Anykey", 
			 Lastname="Familia"};

			app.Contact.Create(newContact);

			// проверка
			
			List<ContactData> newContacts = app.Contact.GetContactList();
			oldContacts.Add(newContact);
			oldContacts.Sort();
			newContacts.Sort();
			//Contact.Count;
			Assert.AreEqual(oldContacts, newContacts);
			Assert.AreEqual(oldContacts.Count, newContacts.Count);

		}


	}
}
