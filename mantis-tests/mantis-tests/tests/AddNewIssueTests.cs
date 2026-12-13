using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace mantis_tests
{
    [TestFixture]
    public class AddNewIssueTests : TestBase
    {
        [Test]
        public void AddNewIssueTest()
        {
            AccountData account = new AccountData()
            {
                Name = "Administrator",
                Password = "root"
            };

            // Проверяем, есть ли проекты
            List<ProjectData> projects = app.API.GetProjectsList(account);

            if (projects.Count == 0)
            {
                // Если проектов нет - создаем новый через API
                ProjectData newProject = new ProjectData()
                {
                    Name = "ProjectForIssue_" + GenerateRandomString(5),
                    Description = "Auto-created for issue test"
                };
                app.API.CreateProject(account, newProject);

                // Обновляем список, чтобы взять созданный проект
                projects = app.API.GetProjectsList(account);
            }

            // Берем первый проект
            ProjectData project = projects[0];

            IssueData issue = new IssueData()
            {
                Summary = "some short text " + GenerateRandomString(5),
                Description = "some log text " + GenerateRandomString(10),
                Category = "General"
            };

            int issueId = app.API.CreateNewIssue(account, project, issue);

            Assert.AreNotEqual(0, issueId, "Баг не был создан.");

            IssueData createdIssue = app.API.GetIssue(account, issueId);

            Assert.IsNotNull(createdIssue, $"Баг с ID {issueId} не найден в системе");
            Assert.AreEqual(issue.Summary, createdIssue.Summary, "Текст Summary не совпадает");
            Assert.AreEqual(issue.Description, createdIssue.Description, "Текст Description не совпадает");
        }
    }
}