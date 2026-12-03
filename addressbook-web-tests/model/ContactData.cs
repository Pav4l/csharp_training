using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations.Schema;
using LinqToDB.Mapping;

namespace addressbook_web_tests.model
{
    [LinqToDB.Mapping.Table(Name = "addressbook")]
    public class ContactData : IEquatable<ContactData>, IComparable<ContactData>
    {
        private string allPhones;

        public ContactData() { }
        public ContactData(string firstname, string lastname)
        {
            Firstname = firstname;
            Lastname = lastname;
        }

        public bool Equals(ContactData other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;
            return Firstname == other.Firstname && Lastname == other.Lastname;
        }

        public override int GetHashCode()
        {
            return (Firstname?.GetHashCode() ?? 0) ^ (Lastname?.GetHashCode() ?? 0);
        }

        public int CompareTo(ContactData other)
        {
            if (Object.ReferenceEquals(other, null)) return 1;
            int byLast = string.Compare(Lastname, other.Lastname, StringComparison.Ordinal);
            if (byLast != 0) return byLast;
            return string.Compare(Firstname, other.Firstname, StringComparison.Ordinal);
        }

        [LinqToDB.Mapping.Column(Name = "id"), PrimaryKey]
        public string Id { get; set; }
        [LinqToDB.Mapping.Column(Name = "firstname")]
        public string Firstname { get; set; }
        [LinqToDB.Mapping.Column(Name = "lastname")]
        public string Lastname { get; set; }
        public string Address { get; set; }
        public string HomePhone { get; set; }
        public string MobilePhone { get; set; }
        public string WorkPhone { get; set; }
        [LinqToDB.Mapping.Column(Name = "deprecated")]
        public string Deprecated { get; set; }
        public string AllPhones {
            get {
                if (allPhones != null)
                {
                    return allPhones;
                }
                else 
                {
                    return (CleanUp(HomePhone) + CleanUp(MobilePhone) + CleanUp(WorkPhone)).Trim();
                }
            
            }
            
            set {
                allPhones = value;
            }
        }

        private string CleanUp(string phone)
        {
            if (phone == null || phone == "")
            {
                return "";
            }
            return Regex.Replace(phone,"[ -()] ", "") + "\r\n";
        }

        public static List<ContactData> GetAll()
        {
            using (AddressBookDB db = new AddressBookDB())
            {
                return (from c in db.Contacts.Where(x => x.Deprecated == "0000-00-00 00:00:00" || x.Deprecated == null) select c).ToList();
            }
        }
    }
}
