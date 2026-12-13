using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Security.Principal;
using System.Text.RegularExpressions;

namespace mantis_tests
{
    public class RegistrationHelper : HelperBase
    {
        public RegistrationHelper(ApplicationManager manager) : base(manager)
        {
        }

        public void Register(AccountData account)
        {
            OpenMainPage();
            OpenRegistrationForm();
            FillRegistrationForm(account);
            SubmitRegistration(account);
            String url = GetConfirmationUrl(account);
            FillPasswordForm(url, account);
            SubmitPasswordForm();
        }

        private string GetConfirmationUrl(AccountData account)
        {
            // Обязательно нажимаем Proceed, чтобы завершить транзакцию в Mantis
            try
            {
                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
                wait.Until(d => d.FindElement(By.LinkText("Proceed"))).Click();
            }
            catch (Exception) { }

            // Ждем письмо
            string message = manager.Mail.GetLastMail(account);

            if (message == null)
            {
                throw new Exception("Письмо не пришло! Проверьте логи James и config_inc.php.");
            }

            Match match = Regex.Match(message, @"http://\S*");
            return match.Value;
        }

        private void FillPasswordForm(string url, AccountData account)
        {
            driver.Url = url;
            driver.FindElement(By.Name("password")).SendKeys(account.Password);
            driver.FindElement(By.Name("password_confirm")).SendKeys(account.Password);
        }

        private void SubmitPasswordForm()
        {
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            // Ждем, пока страница прогрузится после перехода по ссылке
            //WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            // Находим кнопку по тегу button и её классу btn-success
            //wait.Until(d => d.FindElement(By.CssSelector("button.btn-success"))).Click();
        }

        private void OpenRegistrationForm()
        {
            driver.FindElement(By.XPath("//a[@href='signup_page.php']")).Click();

            //прямой переход на страницу
            //driver.Url = "http://localhost/mantisbt-2.26.1/signup_page.php";
        }

        private void FillRegistrationForm(AccountData account)
        {
            driver.FindElement(By.Name("username")).SendKeys(account.Name);
            driver.FindElement(By.Name("email")).SendKeys(account.Email);
        }

        private void SubmitRegistration(AccountData account)
        {
            driver.FindElement(By.CssSelector("input[value='Signup']")).Click();
        }

        private void OpenMainPage()
        {
            manager.Driver.Url = "http://localhost/mantisbt-2.26.1/login_page.php";
        }
    }
}