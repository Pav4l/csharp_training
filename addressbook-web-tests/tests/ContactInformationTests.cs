using addressbook_web_tests.model;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace addressbook_web_tests.tests
{
    [TestFixture]
    public class ContactInformationTests : AuthTestBase
    {
        [Test]
        public void TestContactInformation()
        {
            EnsureContactExists();
            ContactData fromTable = app.Contact.GetContactInformationFromTable(0);
            ContactData fromForm = app.Contact.GetContactInformationEditForm(0);

            Assert.AreEqual(fromTable, fromForm);
            Assert.AreEqual(fromTable.Address, fromForm.Address);
            Assert.AreEqual(fromTable.AllPhones, fromForm.AllPhones);
        }

        /* Old
        [Test]
        public void TestContactInformationFromDetailsPage()
        {
            EnsureContactExists();

            ContactData fromForm = app.Contact.GetContactInformationEditForm(0);
            string[] fromDetails = app.Contact.GetContactInformationFromDetailsPage(0)
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .ToArray();

            // Ожидаемые поля в правильном порядке; пустые — пропускаем
            var expected = new[]
            {
                $"{fromForm.Firstname} {fromForm.Lastname}".Trim(),
                fromForm.Address,
                fromForm.HomePhone,
                fromForm.MobilePhone,
                fromForm.WorkPhone
            }.Where(s => !string.IsNullOrEmpty(s));

            // Каждое значение — отдельной строкой, в правильном порядке
            int lastIdx = -1;
            foreach (var value in expected)
            {
                int idx = Array.FindIndex(fromDetails, lastIdx + 1,
                    line => line == value || line.EndsWith(value));

                Assert.IsTrue(idx > lastIdx,
                    $"'{value}' не найдено в правильном порядке.\n" +
                    $"Строки деталей:\n  {string.Join("\n  ", fromDetails)}");

                lastIdx = idx;
            }
        }*/

        [Test]
        public void TestContactInformationFromDetailsPage()
        {
            EnsureContactExists();

            ContactData fromForm = app.Contact.GetContactInformationEditForm(0);
            string fromDetails = app.Contact.GetContactInformationFromDetailsPage(0);

            // 1. Имя+фамилия: единая последовательность с границами слов
            if (!string.IsNullOrEmpty(fromForm.Firstname) && !string.IsNullOrEmpty(fromForm.Lastname))
            {
                string fullName = $"{fromForm.Firstname} {fromForm.Lastname}";
                Assert.IsTrue(
                    Regex.IsMatch(fromDetails, $@"\b{Regex.Escape(fullName)}\b"),
                    $"Имя+фамилия '{fullName}' не найдены в деталях");
            }

            // 2. Адрес: нормализуем whitespace и ищем как единый блок
            if (!string.IsNullOrEmpty(fromForm.Address))
            {
                string detailsNorm = Regex.Replace(fromDetails, @"\s+", " ").Trim();
                string addressNorm = Regex.Replace(fromForm.Address, @"\s+", " ").Trim();
                Assert.IsTrue(detailsNorm.Contains(addressNorm),
                    $"Адрес '{fromForm.Address}' не найден в деталях");
            }

            // 3. Телефоны: каждый — со своей меткой
            AssertPhoneWithLabel(fromDetails, "Home", fromForm.HomePhone);
            AssertPhoneWithLabel(fromDetails, "Mobile", fromForm.MobilePhone);
            AssertPhoneWithLabel(fromDetails, "Work", fromForm.WorkPhone);
        }

        private static void AssertPhoneWithLabel(string details, string label, string phoneValue)
        {
            if (string.IsNullOrEmpty(phoneValue)) return;

            // Ищем значение по границам (чтобы "123" не совпало с "1234")
            int valueIdx = IndexOfWithBoundaries(details, phoneValue);
            Assert.IsTrue(valueIdx >= 0,
                $"Телефон '{phoneValue}' не найден в деталях");

            // Ищем ближайшую метку ПЕРЕД значением
            string[] allLabels = { "Home", "Mobile", "Work" };
            string closest = null;
            int minDistance = int.MaxValue;

            foreach (string l in allLabels)
            {
                int labelIdx = details.LastIndexOf(l, valueIdx, StringComparison.OrdinalIgnoreCase);
                if (labelIdx >= 0 && (valueIdx - labelIdx) < minDistance)
                {
                    minDistance = valueIdx - labelIdx;
                    closest = l;
                }
            }

            StringAssert.AreEqualIgnoringCase(label, closest ?? "",
                $"Телефон '{phoneValue}' должен идти с меткой '{label}', " +
                $"но ближайшая метка перед ним — '{closest ?? "<нет>"}'");
        }

        private static int IndexOfWithBoundaries(string text, string value)
        {
            int idx = -1;
            while ((idx = text.IndexOf(value, idx + 1, StringComparison.Ordinal)) >= 0)
            {
                bool leftOk = idx == 0 || !char.IsLetterOrDigit(text[idx - 1]);
                bool rightOk = idx + value.Length >= text.Length
                               || !char.IsLetterOrDigit(text[idx + value.Length]);
                if (leftOk && rightOk) return idx;
            }
            return -1;
        }
    }
}
