using System;
using System.Diagnostics;
using System.Threading;
using NUnit.Framework;
using AutoItX3Lib;

namespace addressbook_tests_autoit
{
    public class ApplicationManager
    {
        public static string WINTITLE = "Free Address Book";
        private GroupHelper groupHelper;
        private ContactHelper contactHelper;
        private AutoItX3 aux;

        // Singleton
        private static ApplicationManager instance;

        private ApplicationManager()
        {
            aux = new AutoItX3();

            // Убиваем зависшие процессы перед запуском
            foreach (var process in Process.GetProcessesByName("AddressBook"))
            {
                try { process.Kill(); } catch { }
            }
            Thread.Sleep(1000); // Ждем, пока Windows закроет окна

            aux.Run(@"C:\FreeAddressBookPortable\AddressBook.exe", "", aux.SW_SHOW);
            aux.WinWait(WINTITLE, "", 10);
            aux.WinActive(WINTITLE);
            Thread.Sleep(1000); // Ждем загрузки интерфейса

            groupHelper = new GroupHelper(this);
            contactHelper = new ContactHelper(this);
        }

        public static ApplicationManager GetInstance()
        {
            if (instance == null)
            {
                instance = new ApplicationManager();
            }
            return instance;
        }

        public void Stop()
        {
            // Убиваем все экземпляры приложения после тестов
            foreach (var process in Process.GetProcessesByName("AddressBook"))
            {
                try { process.Kill(); } catch { }
            }
            instance = null; // Сбрасываем синглтон
        }

        public AutoItX3 Aux
        {
            get { return aux; }
        }

        public GroupHelper Groups
        {
            get { return groupHelper; }
        }

        public ContactHelper Contacts
        {
            get { return contactHelper; }
        }
    }
}