using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

namespace mantis_tests
{
    [TestFixture]
    public class ProjectCreationTests : TestBase
    {
        [Test]
        public void TestProjectCreation()
        {
            app.Auth.Login(new AccountData() { Name = "administrator", Password = "root" });

            ProjectData project = new ProjectData()
            {
                Name = "Project_" + GenerateRandomString(10),
                Description = "Description_" + GenerateRandomString(20)
            };

            // Проверяем, что такого проекта еще нет
            Assert.IsFalse(app.Project.IsProjectPresent(project.Name), "Проект с таким именем уже существует!");

            app.Project.Create(project);

            // Проверяем, что проект есть в таблице
            Assert.IsTrue(app.Project.IsProjectPresent(project.Name),
                $"Проект '{project.Name}' не найден в списке после создания!");
        }
    }
}