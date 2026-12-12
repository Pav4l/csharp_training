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
        public void TestProjectDeletion()
        {
            // Авторизуемся под администратором
            app.Auth.Login(new AccountData() { Name = "administrator", Password = "root" });

            // Если проектов нет, создаем один
            if (!app.Project.IsAnyProjectPresent())
            {
                ProjectData projectToDelete = new ProjectData()
                {
                    Name = "ProjectForDeletion_" + GenerateRandomString(10),
                    Description = "To be deleted"
                };
                app.Project.Create(projectToDelete);
            }

            app.Project.DeleteFirstProject();

            Assert.IsTrue(app.Driver.Url.Contains("manage_proj_page.php"));
        }
    }
}