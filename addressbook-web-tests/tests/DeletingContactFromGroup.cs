using addressbook_web_tests.model;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace addressbook_web_tests.tests
{
    [TestFixture]
    public class RemovingContactFromGroupTests : AuthTestBase
    {
        [Test]
        public void TestRemovingContactFromGroup()
        {
            EnsureGroupExists();
            GroupData group = GroupData.GetAll()[0];
            List<ContactData> oldList = group.GetContacts();

            // Гарантируем, что в группе есть хотя бы один контакт
            if (oldList.Count == 0)
            {
                EnsureContactExists();
                ContactData anyContact = ContactData.GetAll()[0];
                app.Contact.AddContactToGroup(anyContact, group);
                oldList = group.GetContacts();
            }

            ContactData contact = oldList[0];

            app.Contact.RemoveContactFromGroup(contact, group);

            List<ContactData> newList = group.GetContacts();
            oldList.Remove(contact);
            oldList.Sort();
            newList.Sort();

            Assert.AreEqual(oldList, newList);
        }
    }
}