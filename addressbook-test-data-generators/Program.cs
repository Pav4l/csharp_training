using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using addressbook_web_tests.tests;
using addressbook_web_tests.model;
using System.Xml;
using System.Xml.Serialization;
using Excel = Microsoft.Office.Interop.Excel;
using Newtonsoft.Json;
using ClosedXML.Excel;

namespace addressbook_test_data_generators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string type = args[0];   // "group" или "contacts"
            int count = Convert.ToInt32(args[1]);
            string filename = args[2];
            string format = args[3];   // "xml" | "json" | "csv" | "excel"

            if (type == "group")
                WriteGroups(GenerateGroups(count), filename, format);
            else if (type == "contacts")
                WriteContacts(GenerateContacts(count), filename, format);
            else
                Console.Out.WriteLine("Unrecognized type: " + type);
        }

        // Генерация
        static List<GroupData> GenerateGroups(int count)
        {
            var groups = new List<GroupData>();
            for (int i = 0; i < count; i++)
            {
                groups.Add(new GroupData(TestBase.GenerateRandomString(10))
                {
                    Header = TestBase.GenerateRandomString(100),
                    Footer = TestBase.GenerateRandomString(100)
                });
            }
            return groups;
        }

        static List<ContactData> GenerateContacts(int count)
        {
            var contacts = new List<ContactData>();
            for (int i = 0; i < count; i++)
            {
                contacts.Add(new ContactData(
                    TestBase.GenerateRandomString(10),   // Firstname
                    TestBase.GenerateRandomString(10))   // Lastname
                {
                    Address = TestBase.GenerateRandomString(100),
                    HomePhone = TestBase.GenerateRandomString(15),
                    MobilePhone = TestBase.GenerateRandomString(15),
                    WorkPhone = TestBase.GenerateRandomString(15)
                });
            }
            return contacts;
        }

        // Запись групп
        static void WriteGroups(List<GroupData> groups, string filename, string format)
        {
            if (format == "xml")
            {
                using (var w = new StreamWriter(filename))
                    new XmlSerializer(typeof(List<GroupData>)).Serialize(w, groups);
            }
            else if (format == "json")
            {
                File.WriteAllText(filename, JsonConvert.SerializeObject(groups, Newtonsoft.Json.Formatting.Indented));
            }
            else if (format == "csv")
            {
                using (var w = new StreamWriter(filename))
                    foreach (var g in groups)
                        w.WriteLine($"{Csv(g.Name)},{Csv(g.Header)},{Csv(g.Footer)}");
            }
            else if (format == "excel")
            {
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.AddWorksheet("Groups");
                    ws.Cell(1, 1).Value = "Name";
                    ws.Cell(1, 2).Value = "Header";
                    ws.Cell(1, 3).Value = "Footer";
                    int row = 2;
                    foreach (var g in groups)
                    {
                        ws.Cell(row, 1).Value = g.Name;
                        ws.Cell(row, 2).Value = g.Header;
                        ws.Cell(row, 3).Value = g.Footer;
                        row++;
                    }
                    wb.SaveAs(filename);
                }
            }
            else Console.Out.WriteLine("Unrecognized format: " + format);
        }

        // Запись контактов
        static void WriteContacts(List<ContactData> contacts, string filename, string format)
        {
            if (format == "xml")
            {
                using (var w = new StreamWriter(filename))
                    new XmlSerializer(typeof(List<ContactData>)).Serialize(w, contacts);
            }
            else if (format == "json")
            {
                File.WriteAllText(filename, JsonConvert.SerializeObject(contacts, Newtonsoft.Json.Formatting.Indented));
            }
            else if (format == "csv")
            {
                using (var w = new StreamWriter(filename))
                    foreach (var c in contacts)
                        w.WriteLine(string.Join(",",
                            Csv(c.Firstname), Csv(c.Lastname), Csv(c.Address),
                            Csv(c.HomePhone), Csv(c.MobilePhone), Csv(c.WorkPhone)));
            }
            else if (format == "excel")
            {
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.AddWorksheet("Contacts");
                    string[] headers = { "Firstname", "Lastname", "Address", "HomePhone", "MobilePhone", "WorkPhone" };
                    for (int i = 0; i < headers.Length; i++)
                        ws.Cell(1, i + 1).Value = headers[i];
                    int row = 2;
                    foreach (var c in contacts)
                    {
                        ws.Cell(row, 1).Value = c.Firstname;
                        ws.Cell(row, 2).Value = c.Lastname;
                        ws.Cell(row, 3).Value = c.Address;
                        ws.Cell(row, 4).Value = c.HomePhone;
                        ws.Cell(row, 5).Value = c.MobilePhone;
                        ws.Cell(row, 6).Value = c.WorkPhone;
                        row++;
                    }
                    wb.SaveAs(filename);
                }
            }
            else Console.Out.WriteLine("Unrecognized format: " + format);
        }

        // Экранируем запятые, чтобы не сломать Split(',') в тестах
        static string Csv(string value) => (value ?? "").Replace(',', ' ');
    }

    /* old
    internal class Program
    {
        static void Main(string[] args)
        {
            int count = Convert.ToInt32(args[0]);
            string format = args[2];

            List<GroupData> groups = new List<GroupData>();
            for (int i = 0; i < count; i++)
            {
                groups.Add(new GroupData(TestBase.GenerateRandomString(10))
                {
                    Header = TestBase.GenerateRandomString(100),
                    Footer = TestBase.GenerateRandomString(100)
                });
            }
            if (format == "excel")
            {
                writeGroupsToExcelFile(groups, args[1]);
            }
            else
            {
                StreamWriter writer = new StreamWriter(args[1]);
                if (format == "csv")
                {
                    writeGroupsToCsvFile(groups, writer);
                }
                else if (format == "xml")
                {
                    writeGroupsToXmlFile(groups, writer);
                }
                else if (format == "json")
                {
                    writeGroupsToJsonFile(groups, writer);
                }
                else
                {
                    System.Console.Out.WriteLine("Unrecognized format " + format);
                }
                writer.Close();
            }
        }

        static void writeGroupsToExcelFile(List<GroupData> groups, string filename)
        {
            Excel.Application app = new Excel.Application();
            app.Visible = true;
            Excel.Workbook wb = app.Workbooks.Add();
            Excel.Worksheet sheet = wb.ActiveSheet;

            int row = 1;
            foreach (GroupData group in groups)
            {
                sheet.Cells[row, 1] = group.Name;
                sheet.Cells[row, 2] = group.Header;
                sheet.Cells[row, 3] = group.Footer;
                row++;
            }
            string fullpath = Path.Combine(Directory.GetCurrentDirectory(), filename);
            File.Delete(fullpath);
            wb.SaveAs(fullpath);

            wb.Close();
            app.Visible = false;
            app.Quit();
        }

        static void writeGroupsToCsvFile(List<GroupData> groups, StreamWriter writer)
        {
            foreach (GroupData group in groups)
            {
                writer.WriteLine(String.Format("${0},${1},${2}",
                    group.Name, group.Header, group.Footer));
            }

        }

        static void writeGroupsToXmlFile(List<GroupData> groups, StreamWriter writer)
        {
            new XmlSerializer(typeof(List<GroupData>)).Serialize(writer, groups);
        }

        static void writeGroupsToJsonFile(List<GroupData> groups, StreamWriter writer)
        {
            writer.Write(JsonConvert.SerializeObject(groups, Newtonsoft.Json.Formatting.Indented));
        }
    }*/
}
