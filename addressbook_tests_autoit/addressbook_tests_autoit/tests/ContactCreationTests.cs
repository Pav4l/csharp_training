using NUnit.Framework;

namespace addressbook_tests_autoit.tests
{
    [TestFixture]
    public class ContactCreationTests : TestBase
    {
        [Test]
        public void TestContactCreation()
        {
            int oldCount = app.Contacts.GetContactCount();

            ContactData newContact = new ContactData() { Firstname = "Petr", Lastname = "Petrov" };
            app.Contacts.Add(newContact);

            int newCount = app.Contacts.GetContactCount();

            Assert.AreEqual(oldCount + 1, newCount);
        }
    }
}