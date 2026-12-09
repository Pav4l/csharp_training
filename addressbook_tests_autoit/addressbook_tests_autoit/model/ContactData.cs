using System;

namespace addressbook_tests_autoit
{
    public class ContactData : IComparable<ContactData>, IEquatable<ContactData>
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }

        public int CompareTo(ContactData other)
        {
            if (other == null) return 1;
            return (Firstname + Lastname).CompareTo(other.Firstname + other.Lastname);
        }

        public bool Equals(ContactData other)
        {
            if (other == null) return false;
            return Firstname == other.Firstname && Lastname == other.Lastname;
        }
    }
}