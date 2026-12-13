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
        public void ProjectRemovalTest()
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

        [Test]
        public void ProjectRemovalSOAPTest()
        {
            AccountData admin = new AccountData() { Name = "administrator", Password = "root" };

            // Получаем список проектов через API
            List<ProjectData> projects = app.API.GetProjectsList(admin);

            // Если проектов нет, создаем один через API
            if (projects.Count == 0)
            {
                ProjectData newProject = new ProjectData()
                {
                    Name = "ProjectForDeletion_" + GenerateRandomString(5),
                    Description = "Auto-created via API for deletion test"
                };

                app.API.CreateProject(admin, newProject);

                // Обновляем список
                projects = app.API.GetProjectsList(admin);
            }

            // Берем первый проект из списка
            ProjectData projectToDelete = projects[0];

            // Удаляем его через API (операция mc_project_delete)
            bool isDeleted = app.API.DeleteProject(admin, projectToDelete.Id);

            Assert.IsTrue(isDeleted, "Сервер сообщил об ошибке при удалении проекта.");

            // Проверяем через API, что проект исчез из списка
            List<ProjectData> projectsAfterDeletion = app.API.GetProjectsList(admin);
            bool isStillExists = projectsAfterDeletion.Any(p => p.Id == projectToDelete.Id);

            Assert.IsFalse(isStillExists, $"Проект '{projectToDelete.Name}' всё ещё существует в базе данных!");
        }
    }
}