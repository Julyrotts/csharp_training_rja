using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace mantis_tests
{
	public class ProjectData : IEquatable<ProjectData>, IComparable<ProjectData>
	{
		//private string name;
		//private string state = null;
		//private string view_state=null;
		//private string description=null;
		// private string inherit_global=null

		public ProjectData() { } // беспараметрический конструктор, для генератора в файл xml
		public ProjectData(string name)
		{
			Name = name;
		}
		
		public string Name { get; set; }		
		public string State { get; set; }		
		public string Inherit_global { get; set; }
		public string View_state { get; set; }
		public string Description { get; set; }
		public string Id { get; set; }
		public int IntId
		{
			get
			{
				int IntId = Int32.Parse(Id);
				return IntId;
			}

			set { IntId = value; }
		}


		public bool Equals(ProjectData other)
		{
			if (Object.ReferenceEquals(other, null))
			{ return false; }
			if (Object.ReferenceEquals(this, other))
			{ return true; }
			return Name == other.Name;
		}

		public override int GetHashCode()
		{
			return Name.GetHashCode();
		}

		public override string ToString()
		{
			return "name=" + Name + "\nId =" + Id + "\nView=" + View_state;
		}

		public int CompareTo(ProjectData other)
		{
			if (Object.ReferenceEquals(other, null))
			{ return 1; }
			return Name.CompareTo(other.Name);

		}	

	}
}
