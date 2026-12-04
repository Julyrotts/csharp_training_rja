using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using LinqToDB.Mapping;
using OpenQA.Selenium.BiDi.BrowsingContext;

namespace WebAddressbookTests
{
	[Table(Name = "addressbook")]
	public class ContactData : IEquatable<ContactData>, IComparable<ContactData>
	{
		[Column (Name = "id"), NotNull, PrimaryKey]

		public string  Id { get; set; }
		public int IntId
		{
			get		
			{ int IntId = Int32.Parse(Id);
			return IntId;}
		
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
		private string aday = "-"; // день годовщины v
		private string amonth = "-"; // месяц годовщины v
		private string ayear = ""; // год годовщины v
		private string new_group = "-"; // группа v
		public string allPhones;
		public string allEmails;
		public string fio; // ФИО
		public string contactDetails; // все о контакте
		[Column (Name="deprecated")]
		public string Deprecated { get; set; } // удален или нет в БД
		public ContactData() { } // беспараметрический конструктор, для генератора в файл xml
		public ContactData(string firstname, string lastname)
		
			{
				this.firstname = firstname;
				this.lastname = lastname;
			}

		[Column(Name = "firstname")]
		public string Firstname
		{
			get
			{
				return firstname;
			}
			set
			{
				firstname = value;
			}

		}
		[Column(Name = "lastname")]
		public string Lastname
		{
			get
			{
				return lastname;
			}
			set
			{
				lastname = value;
			}
		}

		[Column(Name = "middlename")]
		public string Middlename { get; set; }

		[Column(Name = "nickname")]
		public string Nickname { get; set; }

		[Column(Name = "title")]
		public string Title { get; set; }

		[Column(Name = "company")]
		public string Company { get; set; }

		[Column(Name = "address")]
		public string Address { get; set; }

		[Column(Name = "home")]
		public string Home { get; set; }

		[Column(Name = "mobile")]
		public string Mobile { get; set; }

		[Column(Name = "work")]
		public string Work { get; set; }

		[Column(Name = "email")]
		public string Email { get; set; }

		[Column(Name = "email2")]
		public string Email2 { get; set; }

		[Column(Name = "email3")]
		public string Email3 { get; set; }

		[Column(Name = "homepage")]
		public string Homepage { get; set; }

		public string AllPhones {
			get
			{
				if (allPhones != null) { return allPhones; }
				else { return (CleanUpPhone(Home) + CleanUpPhone(Mobile) + CleanUpPhone(Work)).Trim(); }

			}

			set {	allPhones = value; 	}
		} 


		public string AllEmails
		{
			get
			{
				if (allEmails != null) { return allEmails; }
				else { return (CleanUpPhone(Email) + CleanUpPhone(Email2) + CleanUpPhone(Email3)).Trim(); }
			}

			set
			{ allEmails=value;	}
		}
		public string CleanUpPhone(string phone)
		{
			if (phone == null || phone == "") { return ""; }

			//return Regex.Replace(phone, @"[ -()]", "") + "\r\n";
			return phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "") + "\r\n";
		}

		[Column(Name = "bday")]
		public string Bday

		{
			get	{	return bday;   }			
			set	{	bday = value;	}

		}
		[Column(Name = "bmonth")]
		public string Bmonth

		{
			get	{	return bmonth;	}
			set	{	bmonth = value;	}

		}
		[Column(Name = "byear")]
		public string Byear

		{
			get	{	return byear;	}
			set	{	byear = value;	}

		}
		[Column(Name = "aday")]
		public string Aday

		{
			get	{	return aday;	}
			set	{	aday = value;	}

		}
		[Column(Name = "amonth")]
		public string Amonth

		{
			get	{	return amonth;	}
			set	{	amonth = value;	}

		}
		[Column(Name = "ayear")]
		public string Ayear

		{
			get	{	return ayear;	}
			set	{	ayear = value;	}

		}
		public string New_group

		{
			get {	return new_group;	}
			set	{	new_group = value;	}
		}


		public string FIO  // кконструктор для ФИО - склейка
		{
			get
			{
				if (fio != null) { return fio; }
				else { return (CleanUpFIO(Firstname) + CleanUpFIO(Middlename) + CleanUpFIO(Lastname)).Trim(); }
			}

			set { fio = value; }
		}
		public string CleanUpFIO(string fio)
		{
			if (fio == null || fio == "") { return ""; }

			//return Regex.Replace(phone, @"[ -()]", "") + "\r\n";
			return fio.Replace("\\r\\n", "")+ " ";
		}

		public string ContactDetails // кконструктор для подробностей - склейка
		{
			get
			{
				if (contactDetails != null) { return contactDetails; }
				else {
					if (Amonth != null) {

						TextInfo ti = new CultureInfo("en-US", false).TextInfo;
						Amonth = ti.ToTitleCase(Amonth);
						 }

					/*return (Firstname+Middlename+Lastname+Nickname+Title+Company+Address+
					Home+Mobile+Work+Email+Email2+Email3+Homepage+
					Bday.Replace("-", "").Replace("0", "") + Bmonth.Replace("-", "") + Byear+
					Aday.Replace("-", "").Replace("0", "") + Amonth.Replace("-", "") + Ayear).Trim(); */
					string home = "";
					string mobile = "";
					string work = "";

					if (Home != null && Home != "")
					{ home = "H: " + Home; }
					if (Work != null && Work != "")
					{ work = "W: " + Work; }
					if (Mobile != null && Mobile != "")
					{ mobile = "M: " + Mobile; }

					int intByear = 0;
					string byear = "";
					if (Byear != "" || Byear!=null)
					{ if (int.TryParse(Byear, out intByear))
						{
							// Преобразование прошло успешно
							if (intByear > 1876 && intByear <= DateTime.Now.Year)
							{
								int age = DateTime.Now.Year - intByear;
								byear = " " + Byear + " (" + age + ")";
							}
							else { byear = " " + Byear; }
						}
						else
						{
							// Обработка ошибки: строка не является числом
							byear = " " + Byear;
						} }

					int intAyear = 0;
					string ayear = "";
					if (Ayear != "" || Ayear != null)
					{
						if (int.TryParse(Ayear, out intAyear))
						{
							// Преобразование прошло успешно
							if (intAyear > 1876 && intAyear <= DateTime.Now.Year)
							{
								int age = DateTime.Now.Year - intAyear;
								ayear = " "+Ayear + " (" + age + ")";
							}
							else {  ayear = " " + Ayear; }

						}
						else
						{
							// Обработка ошибки: строка не является числом
							ayear = " "+Ayear;
						}
					}

					
					string formatBdate= "";
					string formatAdate = "";
					string formatPhones = "";
					string formatEmail = "";

					if (Bday != "0" || Bmonth != "-" || Byear != "")
					{ formatBdate = "\r\n" + "Birthday"+ DayPoint(Bday.Replace("-", "").Replace("0", ""))+ MonthShift(Bmonth.Replace("-", "")) + byear; } // если что-то от ДР существует, пишем в одну строку

					if (formatBdate != "" && Homepage != "")
					{ formatBdate = "\r\n" + formatBdate; }

					//	if (formatBdate == "" && formatAdate != "")
					//	{ formatBdate = "\r\n"; }

					if (Aday != "0" || Amonth != "-" || Ayear != "")
					{ formatAdate = "\r\n" + "Anniversary" + DayPoint(Aday.Replace("-", "").Replace("0", ""))+ MonthShift(Amonth.Replace("-", "")) + ayear; } // если что-то от годовщины существует, пишем в одну строку

					if (formatBdate == "" && formatAdate != "")
					{ formatBdate = "\r\n"; }

					if (Home != "" || Mobile != "" || Work != "")
					{ formatPhones = "\r\n" + CleanUpDetails(home) + CleanUpDetails(mobile) + CleanUpDetails(work); } // если хоть 1 тел существует, блок есть

					if (Email != "" || Email2 != "" || Email3 != "")
					{ formatEmail = CleanUpDetails(Email)+ CleanUpDetails(Email2) + CleanUpDetails(Email3); } // если хоть 1 мейл существует, блок есть

					if (formatEmail !="" && formatPhones != "") 
					{ formatEmail = "\r\n"+ formatEmail; }

					if (formatPhones=="" && (formatEmail!="" || Homepage!="" || formatBdate!=""|| formatAdate!=""))
					{ formatPhones = "\r\n"; }
					
					if ((formatPhones == "\r\n" && formatEmail == "" && Homepage == ""&& formatBdate == "\r\n")
					||(Homepage == "" && formatBdate == "\r\n"))
					{ 	formatBdate = "";					}

					string homepage = "";
					if (Homepage != null && Homepage != "")
					{ homepage = "\r\nHomepage:\r\n" + Homepage; }
					
					if (homepage=="" && (formatBdate!="")||(homepage == "" && formatBdate == "" && formatAdate != ""))
					{ homepage = "\r\n"; }
					if (homepage == "\r\n" && (formatPhones == "\r\n"|| formatPhones == "") && formatEmail == "")
					{  homepage = ""; }
					if (Homepage != "" && (formatPhones!= "\r\n" || formatPhones != "") && formatEmail == "")
					{ homepage = "\r\n" + homepage; }

					return (FIO + CleanUpDetails(Nickname) + CleanUpDetails(Title) + CleanUpDetails(Company) + CleanUpDetails(Address) 
					+ formatPhones + formatEmail + homepage + formatBdate + formatAdate).Trim();
				}

			}

			set { contactDetails = value; }
		}

		public string CleanUpDetails(string info)
		{
			if (info == null || info == "") { return ""; }			
			return "\r\n" + info;			
		}
		public string DayPoint(string day)
		{
			if (day == null || day == "") { return ""; }
			return " "+day+".";
		}
		public string MonthShift(string month)
		{
			if (month == null || month == "") { return ""; }
			return " " + month;
		}

		public bool Equals(ContactData other)
		{
			if (Object.ReferenceEquals(other, null))
			{ return false; }
			if (Object.ReferenceEquals(this, other))
			{ return true; }
			return (Firstname == other.Firstname) && (Lastname == other.Lastname);
		}

		public override int GetHashCode()
		{
			int hash = Firstname.GetHashCode()+ Lastname.GetHashCode();
			return hash;
		}

		public override string ToString()
		{
			return "Firstname=" + Firstname + " Middlename=" + Middlename +  "Lastname=" + Lastname +
			"\nNickname="+Nickname + "\nAddress=" + Address + "\nHome =" + Home + "\nMobile=" + "\nWork="+Work+
			"\nEmail =" + Email + "\nEmail2 =" + Email2+ "\nEmail3 =" + Email3+	"\nTitle =" + Title +
			"\nCompany =" +Company + "\nHomepage = "+ Homepage;
		}

		public int CompareTo(ContactData other) //  сравниваем, возвращает -1 0 1
		{
			if (Object.ReferenceEquals(other, null)) //  если объект равен null, будет true, надо вернуть fail
			{	return 1;}
			if (Lastname.CompareTo(other.Lastname)!=0) // если не совпало, то fail
			 {
				int compareL = Lastname.CompareTo(other.Lastname);
				return compareL; // -1 1
			}
			int compareF = Firstname.CompareTo(other.Firstname); // возвращаю сравнение по имени
			return compareF; // -1 0 1
		}



		public static List<ContactData> GetAll()
		{
			using (AddressbookDB db = new AddressbookDB()) 
			{ return (from c in db.Contact.Where(x=> x.Deprecated == null) select c).ToList(); }
			//{ return (from c in db.Contact select c).ToList(); }
		}

		public List<GroupData> GetGroups() // к каким группам относится контакт
		{
			using (AddressbookDB db = new AddressbookDB())
			{
				return (from g in db.Groups
						from gcr in db.GCR.Where(p => p.GroupId == g.Id && p.ContactId == Id && g.Deprecated == "0000-00-00 00:00:00")
						select g).Distinct().ToList();
			}

			//.Where(x => x.Deprecated == "0000-00-00 00:00:00"
		}



	}
}
