using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AutoItX3Lib;

namespace addressbook_tests_autoit
{
	public class ApplicationManager
	{
		public static string WINTITLE = "Free Address Book";	
		private AutoItX3 aux;
		protected GroupHelper groupHelper;
		protected ContactHelper contactHelper;
		//private static ThreadLocal<ApplicationManager> app = new ThreadLocal<ApplicationManager>();

		public ApplicationManager() // инициализация полей, которые перечислены выше
		{
			aux= new AutoItX3();
			aux.Run(@"C:\Soft\FreeAddressBookPortable\AddressBook.exe","",aux.SW_SHOW);
			aux.WinWait(WINTITLE);
			aux.WinActivate(WINTITLE);
			Aux.WinActive(WINTITLE);
			groupHelper = new GroupHelper(this);
			contactHelper = new ContactHelper(this);
			//verificationErrors = new StringBuilder();

		}


		public void Stop() 
		{
			aux.ControlClick(WINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d510");
		}

		// блок конструкторов, чтобы методы хелперов были видны тестам, т.к. менеджер их перегородил 

		public AutoItX3 Aux
		{ get { return aux; } }

		public GroupHelper Groups
		{ get { return groupHelper; } }

		public ContactHelper Contact
		{ get { return contactHelper; } }

			


	}
}
