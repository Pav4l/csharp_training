using addressbook_web_tests.model;
using ClosedXML.Excel;
using Newtonsoft.Json;
using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace addressbook_web_tests.tests
{
    [TestFixture]
    public class ContactCreationTests : AuthTestBase
    {
        public static IEnumerable<ContactData> RandomContactDataProvider()
        {
            List<ContactData> contacts = new List<ContactData>();
            for (int i = 0; i < 5; i++)
                contacts.Add(new ContactData(GenerateRandomString(30), GenerateRandomString(30))
                {
                    Address = GenerateRandomString(100),
                    HomePhone = GenerateRandomString(20),
                    MobilePhone = GenerateRandomString(20),
                    WorkPhone = GenerateRandomString(20)
                });
            return contacts;
        }

        public static IEnumerable<ContactData> ContactDataFromXmlFile()
        {
            using (var reader = new StreamReader(FilePath("contacts.xml")))
                return (List<ContactData>)new XmlSerializer(typeof(List<ContactData>)).Deserialize(reader);
        }

        public static IEnumerable<ContactData> ContactDataFromJsonFile()
        {
            return JsonConvert.DeserializeObject<List<ContactData>>(
                File.ReadAllText(FilePath("contacts.json")));
        }

        public static IEnumerable<ContactData> ContactDataFromCsvFile()
        {
            var contacts = new List<ContactData>();
            foreach (var line in File.ReadAllLines(FilePath("contacts.csv")))
            {
                var p = line.Split(',');
                contacts.Add(new ContactData(p[0], p[1])
                {
                    Address = p[2],
                    HomePhone = p[3],
                    MobilePhone = p[4],
                    WorkPhone = p[5]
                });
            }
            return contacts;
        }

        public static IEnumerable<ContactData> ContactDataFromExcelFile()
        {
            var contacts = new List<ContactData>();
            using (var wb = new XLWorkbook(FilePath("contacts.xlsx")))
            {
                var ws = wb.Worksheet(1);
                foreach (var row in ws.RangeUsed().RowsUsed().Skip(1))
                    contacts.Add(new ContactData(
                        row.Cell(1).GetString(),
                        row.Cell(2).GetString())
                    {
                        Address = row.Cell(3).GetString(),
                        HomePhone = row.Cell(4).GetString(),
                        MobilePhone = row.Cell(5).GetString(),
                        WorkPhone = row.Cell(6).GetString()
                    });
            }
            return contacts;
        }

        [Test, TestCaseSource(nameof(RandomContactDataProvider))]
        public void ContactCreationTest(ContactData contact) => CreateAndVerify(contact);

        [Test, TestCaseSource(nameof(ContactDataFromXmlFile))]
        public void ContactCreationFromXmlTest(ContactData contact) => CreateAndVerify(contact);

        [Test, TestCaseSource(nameof(ContactDataFromJsonFile))]
        public void ContactCreationFromJsonTest(ContactData contact) => CreateAndVerify(contact);

        [Test, TestCaseSource(nameof(ContactDataFromCsvFile))]
        public void ContactCreationFromCsvTest(ContactData contact) => CreateAndVerify(contact);

        [Test, TestCaseSource(nameof(ContactDataFromExcelFile))]
        public void ContactCreationFromExcelTest(ContactData contact) => CreateAndVerify(contact);

        private void CreateAndVerify(ContactData contact)
        {
            List<ContactData> oldContacts = app.Contact.GetContactList();
            app.Contact.Create(contact);
            Assert.AreEqual(oldContacts.Count + 1, app.Contact.GetContactCount());

            List<ContactData> newContacts = app.Contact.GetContactList();
            oldContacts.Add(contact);
            oldContacts.Sort();
            newContacts.Sort();
            Assert.AreEqual(oldContacts, newContacts);
        }
    }
}