using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

namespace addressbook_tests_autoit.tests
{
    [TestFixture]
    public class GroupRemovalTests : TestBase
    {
        [Test]
        public void TestGroupRemoval()
        {
            // 1. Узнаем текущее количество групп
            int oldCount = app.Groups.GetGroupCount();

            // 2. Если группа всего одна (или ноль), создаем новую, 
            // так как единственную группу программа удалить не даст.
            if (oldCount <= 1)
            {
                app.Groups.Add(new GroupData() { Name = "GroupForDeletion" });
                oldCount = app.Groups.GetGroupCount(); // обновляем счетчик
            }

            // 3. Удаляем первую группу (индекс 0)
            app.Groups.Remove(0);

            // 4. Проверяем, что количество уменьшилось на 1
            int newCount = app.Groups.GetGroupCount();

            Assert.AreEqual(oldCount - 1, newCount, "Количество групп не уменьшилось после удаления!");
        }
    }
}