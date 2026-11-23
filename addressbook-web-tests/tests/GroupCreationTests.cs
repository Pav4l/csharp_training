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
    public class GroupCreationTests : AuthTestBase
    {
        public static IEnumerable<GroupData> RandomGroupDataProvider()
        {
            List<GroupData> groups = new List<GroupData>();
            for (int i = 0; i < 5; i++)
                groups.Add(new GroupData(GenerateRandomString(30))
                {
                    Header = GenerateRandomString(100),
                    Footer = GenerateRandomString(100)
                });
            return groups;
        }

        public static IEnumerable<GroupData> GroupDataFromXmlFile()
        {
            using (var reader = new StreamReader(FilePath("groups.xml")))
                return (List<GroupData>)new XmlSerializer(typeof(List<GroupData>)).Deserialize(reader);
        }

        public static IEnumerable<GroupData> GroupDataFromJsonFile()
        {
            return JsonConvert.DeserializeObject<List<GroupData>>(
                File.ReadAllText(FilePath("groups.json")));
        }

        public static IEnumerable<GroupData> GroupDataFromCsvFile()
        {
            var groups = new List<GroupData>();
            foreach (var line in File.ReadAllLines(FilePath("groups.csv")))
            {
                var p = line.Split(',');
                groups.Add(new GroupData(p[0]) { Header = p[1], Footer = p[2] });
            }
            return groups;
        }

        public static IEnumerable<GroupData> GroupDataFromExcelFile()
        {
            var groups = new List<GroupData>();
            using (var wb = new XLWorkbook(FilePath("groups.xlsx")))
            {
                var ws = wb.Worksheet(1);
                foreach (var row in ws.RangeUsed().RowsUsed().Skip(1))   // Skip(1) — заголовок
                    groups.Add(new GroupData
                    {
                        Name = row.Cell(1).GetString(),
                        Header = row.Cell(2).GetString(),
                        Footer = row.Cell(3).GetString()
                    });
            }
            return groups;
        }

        [Test, TestCaseSource(nameof(RandomGroupDataProvider))]
        public void GroupCreationTest(GroupData group) => CreateAndVerify(group);

        [Test, TestCaseSource(nameof(GroupDataFromXmlFile))]
        public void GroupCreationFromXmlTest(GroupData group) => CreateAndVerify(group);

        [Test, TestCaseSource(nameof(GroupDataFromJsonFile))]
        public void GroupCreationFromJsonTest(GroupData group) => CreateAndVerify(group);

        [Test, TestCaseSource(nameof(GroupDataFromCsvFile))]
        public void GroupCreationFromCsvTest(GroupData group) => CreateAndVerify(group);

        [Test, TestCaseSource(nameof(GroupDataFromExcelFile))]
        public void GroupCreationFromExcelTest(GroupData group) => CreateAndVerify(group);

        private void CreateAndVerify(GroupData group)
        {
            List<GroupData> oldGroups = app.Group.GetGroupList();
            app.Group.Create(group);
            Assert.AreEqual(oldGroups.Count + 1, app.Group.GetGroupCount());

            List<GroupData> newGroups = app.Group.GetGroupList();
            oldGroups.Add(group);
            oldGroups.Sort();
            newGroups.Sort();
            Assert.AreEqual(oldGroups, newGroups);
        }
    }
}