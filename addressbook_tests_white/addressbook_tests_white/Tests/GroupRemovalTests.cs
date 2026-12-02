using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using TestStack.White;

namespace addressbook_tests_white
{
	[TestFixture]
	public class GroupRemovalTests : TestBase
	{
		
		[Test]
		public void TestGroupRemove()
		{


			// подготовка
			// если надо, создаем
			
			if (app.Groups.GetGroupList().Count == 1) // должна быть минимум 1 группа
			{
				GroupData newGroup = new GroupData()
				{ Name = "first test white" };
				app.Groups.Add(newGroup);
			}
			// получить список групп
			List<GroupData> oldGroups = app.Groups.GetGroupList();
			GroupData toBeRemoved = oldGroups[0];
			//app.Groups.IsNeedToGroupCreate(); // метод тоже рабочий
			//действие		

			//app.Groups.Remove(toBeRemoved);
			app.Groups.Remove(toBeRemoved.Name);

			// проверка
			//Assert.AreEqual(oldGroups.Count - 1, app.Groups.GetGroupCount());

			List<GroupData> newGroups = app.Groups.GetGroupList();

			//oldGroups.Remove(toBeRemoved); // гбрать группу (уточнить механизм в документации!!!)
			oldGroups.RemoveAt(0);
			oldGroups.Sort();
			newGroups.Sort();


			Assert.AreEqual(oldGroups, newGroups);
									

		}


	}
}

