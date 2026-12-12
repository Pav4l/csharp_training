using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

namespace mantis_tests
{
    [TestFixture]
    public class ProjectRemovalTests : TestBase
    {
        [Test]
        public void estProjectDeletion()
        {
            app.Auth.Login(new AccountData() { Name = "administrator", Password = "root" });

            // Если проектов нет, создаем один
            if (!app.Project.IsAnyProjectPresent())
            {
                app.Project.Create(new ProjectData() { Name = "ProjectForDeletion_" + GenerateRandomString(5) });
            }

            // Запоминаем имя проекта, который будем удалять (верхний в списке)
            string projectNameToDelete = app.Project.GetFirstProjectName();
            Assert.IsNotNull(projectNameToDelete, "Не удалось получить имя проекта для удаления");

            app.Project.DeleteFirstProject();

            // Проверяем, что проекта больше нет в таблице
            Assert.IsFalse(app.Project.IsProjectPresent(projectNameToDelete),
                $"Проект '{projectNameToDelete}' всё ещё отображается в списке после удаления!");
        }
    }
}