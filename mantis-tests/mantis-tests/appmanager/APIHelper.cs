using Mantis;
using System;

namespace mantis_tests
{
    public class APIHelper : HelperBase
    {
        public APIHelper(ApplicationManager manager) : base(manager)
        { }

        public int CreateNewIssue(AccountData account, ProjectData project, IssueData issueData)
        {
            Mantis.MantisConnectPortTypeClient client = new Mantis.MantisConnectPortTypeClient();
            Mantis.IssueData issue = new Mantis.IssueData();

            issue.summary = issueData.Summary;
            issue.description = issueData.Description;
            issue.category = issueData.Category;
            issue.project = new Mantis.ObjectRef();
            issue.project.id = project.Id;

            // SOAP возвращает ID как строку, преобразуем в int
            string newIssueIdString = client.mc_issue_addAsync(account.Name, account.Password, issue).Result;
            return int.Parse(newIssueIdString);
        }

        public ProjectData GetFirstProject(AccountData account)
        {
            Mantis.MantisConnectPortTypeClient client = new Mantis.MantisConnectPortTypeClient();

            // Запрашиваем список проектов, доступных пользователю
            var projects = client.mc_projects_get_user_accessibleAsync(account.Name, account.Password).Result;

            var firstProject = projects.FirstOrDefault();

            if (firstProject == null)
            {
                throw new Exception("В системе нет ни одного проекта! Создайте проект перед запуском теста.");
            }

            return new ProjectData()
            {
                Id = firstProject.id,
                Name = firstProject.name
            };
        }

        public IssueData GetIssue(AccountData account, int issueId)
        {
            Mantis.MantisConnectPortTypeClient client = new Mantis.MantisConnectPortTypeClient();

            Mantis.IssueData issueFromMantis = client.mc_issue_getAsync(account.Name, account.Password, issueId.ToString()).Result;

            if (issueFromMantis == null) return null;

            return new IssueData()
            {
                Summary = issueFromMantis.summary,
                Description = issueFromMantis.description,
                Category = issueFromMantis.category
            };
        }

        public List<ProjectData> GetProjectsList(AccountData account)
        {
            Mantis.MantisConnectPortTypeClient client = new Mantis.MantisConnectPortTypeClient();

            var mantisProjects = client.mc_projects_get_user_accessibleAsync(account.Name, account.Password).Result;

            List<ProjectData> result = new List<ProjectData>();

            if (mantisProjects != null)
            {
                foreach (var p in mantisProjects)
                {
                    result.Add(new ProjectData()
                    {
                        Id = p.id,
                        Name = p.name,
                        Description = p.description
                    });
                }
            }
            return result;
        }

        public int CreateProject(AccountData account, ProjectData projectData)
        {
            Mantis.MantisConnectPortTypeClient client = new Mantis.MantisConnectPortTypeClient();

            Mantis.ProjectData newProject = new Mantis.ProjectData();
            newProject.name = projectData.Name;
            newProject.description = projectData.Description;

            // Операция возвращает ID созданного проекта (в виде строки)
            string projectIdStr = client.mc_project_addAsync(account.Name, account.Password, newProject).Result;

            return int.Parse(projectIdStr);
        }

        public bool DeleteProject(AccountData account, string projectId)
        {
            Mantis.MantisConnectPortTypeClient client = new Mantis.MantisConnectPortTypeClient();

            // Операция возвращает true, если удаление прошло успешно
            bool isDeleted = client.mc_project_deleteAsync(account.Name, account.Password, projectId).Result;

            return isDeleted;
        }
    }
}
