using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace mantis_tests
{
    public class ApplicationManager
    {
        protected IWebDriver driver;
        protected string baseURL;

        public RegistrationHelper Registration { get; set; }
        public FtpHelper Ftp { get; set; }
        public JamesHelper James { get; set; }
        public MailHelper Mail { get; set; }
        public LoginHelper Auth { get; set; }
        public ManagementMenuHelper ManagementMenu { get; set; }
        public ProjectManagementHelper Project { get; set; }
        public AdminHelper Admin { get; set; }

        public APIHelper API { get; set; }

        private static ThreadLocal<ApplicationManager> app = new ThreadLocal<ApplicationManager>();

        private ApplicationManager()
        {
             // Указываем путь к папке, где лежит geckodriver.exe
            string geckoDriverDirectory = @"C:\Windows\SysWOW64";
            // Создаём сервис с явным указанием директории драйвера
            FirefoxDriverService service = FirefoxDriverService.CreateDefaultService(geckoDriverDirectory);
            driver = new FirefoxDriver(service);
            baseURL = "http://localhost/mantisbt-2.26.1/";

            Registration = new RegistrationHelper(this);
            Ftp = new FtpHelper(this);
            James = new JamesHelper(this);
            Mail = new MailHelper(this);
            Admin = new AdminHelper(this, baseURL);
            API = new APIHelper(this);

            Auth = new LoginHelper(this);
            ManagementMenu = new ManagementMenuHelper(this);
            Project = new ProjectManagementHelper(this);

            driver.Manage().Window.Maximize();
        }

        ~ApplicationManager()
        {
            try
            {
                driver.Quit();
            }
            catch (Exception)
            {
                // Ignore errors if unable to close the browser
            }
        }

        public static ApplicationManager GetInstance()
        {
            if (! app.IsValueCreated)
            {
                ApplicationManager newInstance = new ApplicationManager();
                newInstance.driver.Url = newInstance.baseURL + "/login_page.php";
                app.Value = newInstance;
            }
            return app.Value;
        }

        public IWebDriver Driver
        {
            get
            {
                return driver;
            }
        }

        public static void StopCurrentThread()
        {
            if (app.IsValueCreated)
            {
                try
                {
                    app.Value.Driver?.Quit();
                }
                catch (Exception)
                {
                    // Ignore errors if unable to close the browser
                }
                finally
                {
                    app = new ThreadLocal<ApplicationManager>();
                }
            }
        }
    }
}
