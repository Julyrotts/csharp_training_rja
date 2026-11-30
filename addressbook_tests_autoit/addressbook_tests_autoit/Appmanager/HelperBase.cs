using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using AutoItX3Lib;


namespace addressbook_tests_autoit
{
	public class HelperBase
	{
		protected string WINTITLE;
		protected AutoItX3 aux;

		protected ApplicationManager manager { get; }
		public HelperBase(ApplicationManager manager)
		{
			this.manager = manager;
			WINTITLE= ApplicationManager.WINTITLE;
			this.aux = manager.Aux;
		}



		
	}
}