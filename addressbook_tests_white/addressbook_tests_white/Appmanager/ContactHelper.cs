using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;
using NUnit.Framework;
using TestStack.White;
using TestStack.White.InputDevices;
using TestStack.White.UIItems;
using TestStack.White.UIItems.Finders;
using TestStack.White.UIItems.TableItems;
using TestStack.White.UIItems.TreeItems;
using TestStack.White.UIItems.WindowItems;
using TestStack.White.WindowsAPI;


namespace addressbook_tests_white
{
	
	public class ContactHelper : HelperBase
	{
		public ContactHelper(ApplicationManager manager) : base(manager) { }



		public static string CONTACTWINTITLE = "Contact Editor";
		public void ContactSaveAndCloseDialog(Window dialog)
		{
			dialog.Get<Button>("uxSaveAddressButton").Click();
		}

		public Window OpenContactDialog()
		{
			manager.MainWindow.Get<Button>("uxNewAddressButton").Click();
			return manager.MainWindow.ModalWindow(CONTACTWINTITLE);
		}

		public void Create(ContactData newContact)
		{
			Window dialog = OpenContactDialog();
			
			//  ueFirstNameAddressTextBox
			//  ueLastNameAddressTextBox
			TextBox firstnameTextBox = (TextBox)dialog.Get(SearchCriteria.ByAutomationId("ueFirstNameAddressTextBox"));
			firstnameTextBox.Enter(newContact.Firstname);
			TextBox lastnameTextBox = (TextBox)dialog.Get(SearchCriteria.ByAutomationId("ueLastNameAddressTextBox"));
			lastnameTextBox.Enter(newContact.Lastname);
						
			//Keyboard.Instance.PressSpecialKey(KeyboardInput.SpecialKeys.RETURN);
			ContactSaveAndCloseDialog(dialog); // равнозначно нажатию ENTER
			contactCache = null; // сбросить кеш
		}

		public void Remove(ContactData toBeRemoved)
		{
			Table contactTable = manager.MainWindow.Get<Table>(SearchCriteria.ByAutomationId("uxAddressGrid"));
			List<TableRow> contactTableRows = contactTable.Rows;
			TableRow toRemoveContact = null;			

			foreach (TableRow contactrow in contactTableRows)
			{
				bool find = false;
				string firstname = toBeRemoved.Firstname;
				if (toBeRemoved.Firstname == "")
				{firstname = "(не определено)"; }
				string lastname = toBeRemoved.Lastname;
				if (toBeRemoved.Lastname == "")
				{ lastname = "(не определено)"; }
				// получить ячейку  и считать текст
				//string cellText = contactrow.Cells.Text;
				TableCells cells = contactrow.Cells;
				//int i;
				if ((cells[0].Value).ToString() == firstname )
				{
					if ((cells[1].Value).ToString() == lastname)
					{
						contactrow.Click();
						find = true;
						
					}
				}
				if (find) { break; }
			}

			//var toRemoveFirstname = manager.MainWindow.Get(SearchCriteria.ByText(toBeRemoved.Firstname)); // Находим по имени
																											  // проверить фамилию
			//	toRemoveContact.Click();

				manager.MainWindow.Get<Button>("uxDeleteAddressButton").Click();
				Window submit = manager.MainWindow.ModalWindow("Question");
				// 592304 - кнопка Дa
				submit.Get<Button>(SearchCriteria.ByText("Yes")).Click();
				contactCache = null; // сбросить кеш
			}
		


		private List<ContactData> contactCache = null;
		public List<ContactData> GetContactList()
		{
			if (contactCache == null)
			{
				contactCache = new List<ContactData>();

				Window mainContactList = manager.MainWindow;
				// таблица контактов uxAddressGrid
				// строки
				// ячейки

				Table contactTable = mainContactList.Get<Table>(SearchCriteria.ByAutomationId("uxAddressGrid"));
				// Получить коллекцию строк
				List<TableRow> contactTableRows = contactTable.Rows;

				// перебрать строки
				foreach (TableRow contactrow in contactTableRows)
				{
					// получить ячейку  и считать текст
					//string cellText = contactrow.Cells.Text;
					TableCells cells = contactrow.Cells;
					string fnameCellText = "";
					if ((cells[0].Value).ToString() != "(не определено)")
					{ fnameCellText = (cells[0].Value).ToString(); } // из ячейки с колонкой имен
					
					string lnameCellText = "";
					if ((cells[1].Value).ToString() != "(не определено)")
					{ lnameCellText = (cells[1].Value).ToString(); } // из ячейки с колонкой фамилий
					//TableCells fnameCellText = cells[0]; // из ячейки с колонкой имен
					//TableCells lnameCellText = cells[1];  // из ячейки с колонкой фамилий					

					contactCache.Add(new ContactData() 
					{ Firstname = fnameCellText,
					 Lastname = lnameCellText
					});
				}			

			}
			return new List<ContactData>(contactCache);

		}


	}
}
