using NUnit.Framework;

namespace addressbook_tests_autoit.tests
{
    [TestFixture]
    public class ContactRemovalTests : TestBase
    {
        [Test]
        public void TestContactRemoval()
        {
            // 1. Узнаем текущее количество контактов
            int oldCount = app.Contacts.GetContactCount();

            // 2. Если контактов нет, создаем один, чтобы было что удалять
            if (oldCount == 0)
            {
                app.Contacts.Add(new ContactData() { Firstname = "Test", Lastname = "Test" });
                oldCount = app.Contacts.GetContactCount();
            }

            // 3. Удаляем первый контакт (вызов метода из ContactHelper)
            app.Contacts.Remove(0);

            // 4. Считаем контакты "после"
            int newCount = app.Contacts.GetContactCount();

            // 5. Проверяем, что количество уменьшилось на 1
            Assert.AreEqual(oldCount - 1, newCount);
        }
    }
}