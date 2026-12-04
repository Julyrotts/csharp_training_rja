using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using LinqToDB.Mapping;

namespace WebAddressbookTests
{

	[Table(Name = "group_list")]
	public class GroupData : IEquatable<GroupData>, IComparable<GroupData>
	{
		//private string name;
		//private string header=null;
		//private string footer=null;

		public GroupData() { } // беспараметрический конструктор, для генератора в файл xml
		public GroupData(string name)
		{
			Name = name;
		}
		[Column(Name = "group_name"), NotNull]
		public string Name { get; set; }

		[Column(Name = "group_header"), NotNull]
		public string Header { get; set; }

		[Column(Name = "group_footer"), NotNull]
		public string Footer { get; set; }

		[Column(Name = "group_id"), PrimaryKey, Identity, NotNull]
		public string Id { get; set; }
		[Column(Name = "deprecated")]
		public string Deprecated { get; set; } // удален или нет в БД

		public bool Equals(GroupData other)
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
			return "name=" + Name + "\nHeader =" + Header + "\nFooter=" + Footer;
		}

		public int CompareTo(GroupData other)
		{
			if (Object.ReferenceEquals(other, null))
			{ return 1; }
			return Name.CompareTo(other.Name);

		}

		public static List<GroupData> GetAll()
		{
		using (AddressbookDB db = new AddressbookDB()) 
		{return (from g in db.Groups select g).ToList(); }
		}

		public List<ContactData> GetContacts()
		{
			using (AddressbookDB db = new AddressbookDB()) 
			{ return (from c in db.Contact 
					from gcr in db.GCR.Where(p=> p.GroupId == Id && p.ContactId==c.Id && c.Deprecated == null) select c).Distinct().ToList(); }

			//.Where(x => x.Deprecated == "0000-00-00 00:00:00"
		}





	}

}
