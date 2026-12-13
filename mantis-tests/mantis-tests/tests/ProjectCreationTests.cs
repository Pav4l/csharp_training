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
        public void ProjectCreationTest()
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

        [Test]
        public void ProjectCreationTestSOAP()
        {
            AccountData admin = new AccountData() { Name = "administrator", Password = "root" };

            ProjectData project = new ProjectData()
            {
                Name = "API_Project_" + GenerateRandomString(10),
                Description = "Description_" + GenerateRandomString(20)
            };

            // Проверяем через API, что такого проекта нет
            var projectsBefore = app.API.GetProjectsList(admin);
            Assert.IsFalse(projectsBefore.Any(p => p.Name == project.Name), "Проект уже существует!");

            // Создаем через API (операция mc_project_add)
            int newProjectId = app.API.CreateProject(admin, project);

            // Проверяем через API, что проект появился
            var projectsAfter = app.API.GetProjectsList(admin);
            Assert.IsTrue(projectsAfter.Any(p => p.Name == project.Name), "Проект не найден после создания!");

            // Чистим за собой базу, чтобы не засорять её
            //app.API.DeleteProject(admin, newProjectId.ToString());
        }
    }
}