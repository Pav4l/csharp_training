using addressbook_web_tests.model;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LinqToDB.Internal.Common.ErrorHelper;

namespace addressbook_web_tests.tests
{
    public class AddingContactToGroupTests : AuthTestBase
    {
        [Test]
        public void TestAddingContactToGroup()
        {
            EnsureGroupExists();
            GroupData group = GroupData.GetAll()[0];
            List<ContactData> oldList = group.GetContacts();

            // Ищем контакт, которого нет в группе
            List<ContactData> candidates = ContactData.GetAll().Except(oldList).ToList();

            ContactData contact;
            if (candidates.Count == 0)
            {
                // Все контакты уже в группе (или GetAll пуст) — создаём новый
                contact = new ContactData(
                    GenerateRandomString(10),
                    GenerateRandomString(10));
                app.Contact.Create(contact);

                contact = ContactData.GetAll()
                    .Except(oldList)
                    .First();
            }
            else
            {
                contact = candidates[0];
            }

            app.Contact.AddContactToGroup(contact,group);


            List<ContactData> newList = group.GetContacts();
            oldList.Add(contact);
            oldList.Sort();
            newList.Sort();

            Assert.AreEqual(oldList, newList);
        }
    }
}
