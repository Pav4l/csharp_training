using System;
using System.Collections.Generic;
using System.Text;
using OpenQA.Selenium;

namespace mantis_tests
{
    public class ManagementMenuHelper : HelperBase
    {
        public ManagementMenuHelper(ApplicationManager manager) : base(manager) { }

        public void GoToManageProjectsPage()
        {
            if (driver.Url.Contains("manage_proj_page.php")) return;

            // Ищем ссылку, которая ведет на страницу управления
            if (!driver.Url.Contains("manage_overview_page.php"))
            {
                driver.FindElement(By.CssSelector("a[href*='manage_overview_page.php']")).Click();
            }

            // Кликаем по ссылке Projects
            driver.FindElement(By.CssSelector("a[href*='manage_proj_page.php']")).Click();
        }
    }
}
