using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using TestStack.White;

namespace addressbook_tests_white
{
	public class TestBase
	{
		public ApplicationManager app;

		[TestFixtureSetUp]
		//[SetUp]
	public void initApplication()
	{
	app = new ApplicationManager();
	}

		[TestFixtureTearDown]
		//[TearDown]

		public void StopApplication()
		{  app.Stop(); }

	}
}
