using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace addressbook_tests_white
{
	public class ContactData : IComparable<ContactData>, IEquatable<ContactData>
	{

		public string Firstname { get; set; }
		public string Lastname { get; set; }

		public string Id { get; set; } // Identifier
		public int IntId
		{
			get
			{	int IntId = Int32.Parse(Id);
				return IntId;	}
			set { IntId = value; }
		}

		private string firstname; // имя v			
		private string lastname; // фамилия v
								 //private string middlename = ""; // отчество v
								 //private string nickname = ""; // ник v
								 //private string title = "";  // название v
								 //private string company = "";  // компания v
								 //private string address = "";  // адрес v
								 //private string home = "";  // домашний тел v
								 //private string mobile = ""; // мобильный v
								 //private string work = ""; // рабочий v
								 //private string email = ""; // email v
								 //private string email2 = ""; // email 2 v
								 //private string email3 = ""; // email 3 v
								 //private string homepage = ""; // сайт? v
		private string bday = "5"; // день рождения v
		private string bmonth = "March"; // месяц рождения v
		private string byear = "1987"; // год рождения v
	
		private string new_group = "-"; // группа v

		/*public ContactData(string firstname, string lastname)

		{
			this.firstname = firstname;
			this.lastname = lastname;
			} */

		/*public ContactData(string firstname, string lastname)

	{
		this.firstname = firstname;
		this.lastname = lastname;
		} */

		public string Middlename { get; set; }		
		public string Nickname { get; set; }	// personal title	
		public string Note { get; set; }		
		public string Company { get; set; }		// company name
		public string Address { get; set; }		// Location
		public string Home { get; set; }		
		public string Mobile { get; set; }		
		public string Work { get; set; }		
		public string Email { get; set; }		
		public string Email2 { get; set; }		
		public string Email3 { get; set; }		
		public string Web { get; set; }



		public bool Equals(ContactData other)
		{
			if (Object.ReferenceEquals(other, null))
			{ return false; }
			if (Object.ReferenceEquals(this, other))
			{ return true; }
			return (Firstname == other.Firstname) && (Lastname == other.Lastname);
		}
		public int CompareTo(ContactData other) //  сравниваем, возвращает -1 0 1
		{
			if (Object.ReferenceEquals(other, null)) //  если объект равен null, будет true, надо вернуть fail
			{ return 1; }
			if (Lastname.CompareTo(other.Lastname) != 0) // если не совпало, то fail
			{
				int compareL = Lastname.CompareTo(other.Lastname);
				return compareL; // -1 1
			}
			int compareF = Firstname.CompareTo(other.Firstname); // возвращаю сравнение по имени
			return compareF; // -1 0 1
		}



	}
}
