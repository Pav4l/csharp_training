using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace mantis_tests
{
    public class ProjectManagementHelper : HelperBase
    {
        public ProjectManagementHelper(ApplicationManager manager) : base(manager) { }

        public void Create(ProjectData project)
        {
            manager.ManagementMenu.GoToManageProjectsPage();

            // Нажимаем "Create New Project"
            driver.FindElement(By.XPath("//button[contains(text(), 'Create New Project')]")).Click();

            // Заполняем поля проекта: имя и описание
            Type(By.Id("project-name"), project.Name);
            if (project.Description != null)
            {
                Type(By.Id("project-description"), project.Description);
            }

            // Нажимаем "Add Project"
            driver.FindElement(By.XPath("//input[@value='Add Project']")).Click();
        }

        public bool IsAnyProjectPresent()
        {
            manager.ManagementMenu.GoToManageProjectsPage();

            // Ищем ссылки на редактирование проектов
            var projects = driver.FindElements(By.CssSelector("a[href^='manage_proj_edit_page.php?project_id=']"));
            return projects.Count > 0;
        }

        public void DeleteFirstProject()
        {
            manager.ManagementMenu.GoToManageProjectsPage();

            // Находим все проекты и кликаем по первому в списке (верхнему)
            var projects = driver.FindElements(By.CssSelector("a[href^='manage_proj_edit_page.php?project_id=']"));
            if (projects.Count == 0) return;

            projects[0].Click();

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

            // Нажимаем "Delete Project" на странице редактирования
            driver.FindElement(By.XPath("//button[@formaction='manage_proj_delete.php']")).Click();

            // Ждем страницу подтверждения и нажимаем "Delete Project"
            driver.FindElement(By.XPath("//input[@value='Delete Project']")).Click();
        }

        public bool IsProjectPresent(string projectName)
        {
            manager.ManagementMenu.GoToManageProjectsPage();

            // Ищем все ссылки на проекты
            var projectLinks = driver.FindElements(By.CssSelector("a[href^='manage_proj_edit_page.php?project_id=']"));

            foreach (var link in projectLinks)
            {
                if (link.Text.Trim() == projectName)
                {
                    return true;
                }
            }
            return false;
        }

        public string GetFirstProjectName()
        {
            manager.ManagementMenu.GoToManageProjectsPage();
            var projectLinks = driver.FindElements(By.CssSelector("a[href^='manage_proj_edit_page.php?project_id=']"));
            if (projectLinks.Count > 0)
            {
                return projectLinks[0].Text.Trim();
            }
            return null;
        }
    }
}