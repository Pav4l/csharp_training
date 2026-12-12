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
            // Авторизуемся под администратором
            app.Auth.Login(new AccountData() { Name = "administrator", Password = "root" });

            // Создаем проект
            ProjectData project = new ProjectData()
            {
                Name = "Project_" + GenerateRandomString(10),
                Description = "Description_" + GenerateRandomString(20)
            };

            app.Project.Create(project);

            Assert.IsTrue(app.Driver.Url.Contains("manage_proj_page.php"), "Не удалось создать проект");
        }
    }
}