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
using TestStack.White.UIItems.TreeItems;
using TestStack.White.UIItems.WindowItems;
using TestStack.White.WindowsAPI;

namespace addressbook_tests_white
{
	public class GroupHelper : HelperBase
	{
		public GroupHelper(ApplicationManager manager) : base(manager) { }

		public static string GROUPWINTITLE= "Group editor";
		//private List<GroupData> list = new List<GroupData>();
		public List<GroupData> GetGroupList()
		{
			List<GroupData> list = new List<GroupData>();
			Window dialog = OpenGroupsDialog();
			Tree tree = dialog.Get<Tree>("uxAddressTreeView");
			TreeNode root = tree.Nodes[0];
			foreach (TreeNode item in root.Nodes)
			{
				list.Add(new GroupData() { Name = item.Text });
			}			
			
			CloseGroupsDialog(dialog);

			return list;
		}

		public void Add(GroupData newGroup)
		{
			Window dialog = OpenGroupsDialog();
			dialog.Get<Button>("uxNewAddressButton").Click();
			TextBox textBox = (TextBox) dialog.Get(SearchCriteria.ByControlType(ControlType.Edit));
			textBox.Enter(newGroup.Name);

			Keyboard.Instance.PressSpecialKey(KeyboardInput.SpecialKeys.RETURN);
			
			CloseGroupsDialog(dialog);

			//return this;
		}

		public void Remove(string groupName)
		{
			Window dialog = OpenGroupsDialog();

			
			Tree tree = dialog.Get<Tree>("uxAddressTreeView");
			TreeNode root = tree.Nodes[0];
			TreeNode trargetNode = null;

		/*	foreach (TreeNode item in root.Nodes)
			{
				if (item.Text == groupName)
				{//list.Add(new GroupData() { Name = item.Text });
					trargetNode = item;
					trargetNode.Select();
					//return;
				}
				//else { System.Console.Out.Write("no such group"); }
			} */

					
			var toRemoveNode = dialog.Get(SearchCriteria.ByText(groupName)); // Находим узел
			toRemoveNode.Click(); // Выбираем узел	

			dialog.Get<Button>("uxDeleteAddressButton").Click();
						
			Window removing = dialog.ModalWindow("Delete group");
			removing.Get<Button>("uxOKAddressButton").Click();

			// окно для удаления групп DeleteGroupForm
			// дерево для удаления uxTreeView
			// кнопка подтверждения uxOKAddressButton

			CloseGroupsDialog(dialog);
			
		}


		public void CloseGroupsDialog(Window dialog)
		{
			dialog.Get<Button>("uxCloseAddressButton").Click(); 
		}

		public Window OpenGroupsDialog()
		{
			manager.MainWindow.Get<Button>("groupButton").Click();
			return manager.MainWindow.ModalWindow(GROUPWINTITLE);
		}
			


		public GroupHelper IsNeedToGroupCreate()  // необходимо ли создать группу?

		{
			
			if (IsGroupCreated())  // если группа только одна
			{
				GroupData newGroup = new GroupData()
				{ Name = "test white" }; 
				
				Add(newGroup);  // создать хоть +1 одну группу
				return this;
			}
			return this;
		}

		public bool IsGroupCreated() // есть ли хоть одна+1 группа да/нет?
		{			
			return GetGroupList().Count == 1;
			
		}


	}
}
