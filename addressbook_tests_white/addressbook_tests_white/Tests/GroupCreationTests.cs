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
	public class GroupCreationTests : TestBase
	{
		[Test]
		public void SimpleTest()
		{
			System.Console.Out.Write("запуск работает");
		}

			[Test]
		public void TestGroupCreation()
		{

			List<GroupData> oldGroups = app.Groups.GetGroupList();

			GroupData newGroup = new GroupData()
			{ Name = "test white" };

			app.Groups.Add(newGroup);

			List<GroupData> newGroups = app.Groups.GetGroupList();
			
			oldGroups.Add(newGroup);
			oldGroups.Sort();
			newGroups.Sort();


			Assert.AreEqual(oldGroups, newGroups); 
			
		}


	}
}
