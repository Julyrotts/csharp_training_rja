using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using TestStack.White;
using TestStack.White.UIItems;
using TestStack.White.UIItems.WindowItems;


namespace addressbook_tests_white
{
	public class ApplicationManager
	{
		public static string WINTITLE = "Free Address Book";	
		protected GroupHelper groupHelper;
		protected ContactHelper contactHelper;
		//private static ThreadLocal<ApplicationManager> app = new ThreadLocal<ApplicationManager>();

		public ApplicationManager() // инициализация полей, которые перечислены выше
		{
			Application app = Application.Launch(@"C:\Soft\FreeAddressBookPortable\AddressBook.exe");
			MainWindow = app.GetWindow(WINTITLE);
		
			groupHelper = new GroupHelper(this);
			contactHelper = new ContactHelper(this);
			//verificationErrors = new StringBuilder();

		}


		public void Stop() 
		{
			MainWindow.Get<Button>("uxExitAddressButton").Click();		
		}

		// блок конструкторов, чтобы методы хелперов были видны тестам, т.к. менеджер их перегородил 

		public Window MainWindow
		{ get; private set; }

		public GroupHelper Groups
		{ get { return groupHelper; }  }

		public ContactHelper Contact
		{ get { return contactHelper; } }

			


	}
}
