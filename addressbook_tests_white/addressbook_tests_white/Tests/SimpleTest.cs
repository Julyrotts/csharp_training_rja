using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using TestStack.White.UIItems;
using TestStack.White.UIItems.Finders;
using TestStack.White.UIItems.TreeItems;
using TestStack.White.UIItems.WindowItems;

namespace addressbook_tests_white
{
	[TestFixture]
	public class SimpleTests : TestBase
	{
		[Test]

		public void SimpleTest()
		{

			List<GroupData> oldGroups = app.Groups.GetGroupList();
			GroupData toBeRemoved = oldGroups[0];
			string name = toBeRemoved.Name;
			app.MainWindow.Get<Button>("groupButton").Click();
			Window dialog = app.MainWindow.ModalWindow("Group editor");
				
				Tree tree = dialog.Get<Tree>("uxAddressTreeView");
				TreeNode root = tree.Nodes[0];
				TreeNode trargetNode = null;

				foreach (TreeNode item in root.Nodes)
					{
						if (item.Text == name)
						{//list.Add(new GroupData() { Name = item.Text });
							trargetNode = item;
							trargetNode.Select();
							//return;
						}
						//else { System.Console.Out.Write("no such group"); }
					} 

				/*var toRemoveNode = dialog.Get(SearchCriteria.ByText(name)); // Находим узел
				toRemoveNode.Click(); // Выбираем узел	*/

				dialog.Get<Button>("uxDeleteAddressButton").Click();

				Window removing = dialog.ModalWindow("Delete group");
				removing.Get<Button>("uxOKAddressButton").Click();

		// окно для удаления групп DeleteGroupForm
		// дерево для удаления uxTreeView
		// кнопка подтверждения uxOKAddressButton

		dialog.Get<Button>("uxCloseAddressButton").Click();

	
		}

	}
}