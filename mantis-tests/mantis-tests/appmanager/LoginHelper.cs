using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace mantis_tests
{
    public class LoginHelper : HelperBase
    {
        public LoginHelper(ApplicationManager manager) : base(manager) { }

        public void Login(AccountData account)
        {
            driver.Url = "http://localhost/mantisbt-2.26.1/login_page.php";

            // Если MantisBT перенаправил на главную, значит мы уже авторизованы
            if (!driver.Url.Contains("login_page.php"))
            {
                return;
            }

            // Логин
            driver.FindElement(By.Id("username")).SendKeys(account.Name);
            driver.FindElement(By.CssSelector("input[type='submit'][value='Login']")).Click();

            // Ждем страницу с паролем и вводим пароль
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(d => d.FindElement(By.Id("password")));

            driver.FindElement(By.Id("password")).SendKeys(account.Password);
            driver.FindElement(By.CssSelector("input[type='submit'][value='Login']")).Click();

            // Ждем перехода на главную
            wait.Until(d => d.Url.Contains("account_page.php") || d.Url.Contains("my_view_page.php"));
        }
    }
}