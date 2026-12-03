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
	public class ContactRemovalTests : TestBase
	{
		[Test]
		public void ContactRemovalTest()
		{

			// подготовка
			// если надо, создаем

			if (app.Contact.GetContactList().Count == 0) // 
			{
				ContactData newContact = new ContactData()
				{
					Firstname = "Anykey",
					Lastname = "Familia"
				}; ;
				app.Contact.Create(newContact);
			}
			// получить список контактов из кеша
		
			List<ContactData> oldContacts = app.Contact.GetContactList(); // получить начальный список контактов

			ContactData toBeRemoved = oldContacts[0];
			
			app.Contact.Remove(toBeRemoved);

			// проверка

			List<ContactData> newContacts = app.Contact.GetContactList();
			oldContacts.RemoveAt(0);
			oldContacts.Sort();
			newContacts.Sort();
			//Contact.Count;
			Assert.AreEqual(oldContacts, newContacts);
			Assert.AreEqual(oldContacts.Count, newContacts.Count);

		}


	}
}
