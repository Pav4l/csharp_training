using System;
using System.IO;
using NUnit.Framework;

namespace mantis_tests
{
    [TestFixture]
    public class AccountCreationTests : TestBase
    {
        [OneTimeSetUp]
        public void setUpConfig()
        {
            // Делаем бэкап файла на FTP
            app.Ftp.BackupFile("/config/config_inc.php");

            // Открываем ЛОКАЛЬНЫЙ файл (используем FilePath из TestBase)
            using (Stream localFile = File.Open(FilePath("config_inc.php"), FileMode.Open))
            {
                // Загружаем его на FTP, передавая localFile
                app.Ftp.UploadFile("/config/config_inc.php", localFile);
            }
        }

        [Test]
        public void AccountRegistrationTest()
        {
            string uniqueName = "testuser_" + GenerateRandomString(5);

            AccountData account = new AccountData()
            {
                Name = uniqueName,
                Password = "password",
                Email = uniqueName + "@localhost.localdomain"
            };
            
            List<AccountData> accounts = app.Admin.GetAllAccounts();
            AccountData existingAccount = accounts.Find(x => x.Name == account.Name);
            if (existingAccount != null)
            {
                app.Admin.DeleteAccount(existingAccount);
            }

            app.James.Delete(account);
            app.James.Add(account);

            app.Registration.Register(account);
        }

        [OneTimeTearDown]
        public void restoreConfig()
        {
            app.Ftp.RestoreBuckupFile("/config/config_inc.php");
        }
    }
}