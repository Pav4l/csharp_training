using System;
using System.Collections.Generic;
using System.Text;
using MinimalisticTelnet;
using System.Threading;

namespace mantis_tests
{
    public class JamesHelper : HelperBase
    {
        public JamesHelper(ApplicationManager manager) : base(manager) { }

        public void Add(AccountData account)
        {
            if (Verify(account))
            {
                return;
            }
            TelnetConnection telnet = LoginToJames();
            telnet.WriteLine("adduser " + account.Name + " " + account.Password);

            Thread.Sleep(500); // Ждем, пока James создаст пользователя и ответит
            System.Console.Out.WriteLine(telnet.Read());

            telnet.WriteLine("quit");
        }

        public void Delete(AccountData account)
        {
            if (!Verify(account))
            {
                return;
            }
            TelnetConnection telnet = LoginToJames();
            telnet.WriteLine("deluser " + account.Name);

            Thread.Sleep(500); // Ждем удаления
            System.Console.Out.WriteLine(telnet.Read());

            telnet.WriteLine("quit");
        }

        public bool Verify(AccountData account)
        {
            TelnetConnection telnet = LoginToJames();
            telnet.WriteLine("verify " + account.Name);

            Thread.Sleep(500);
            string s = telnet.Read();
            System.Console.Out.WriteLine(s);

            telnet.WriteLine("quit");

            // Если пришла пустая строка, значит произошла ошибка или юзера нет
            if (string.IsNullOrEmpty(s))
            {
                return false;
            }

            return !s.Contains("does not exist");
        }

        private TelnetConnection LoginToJames()
        {
            TelnetConnection telnet = new TelnetConnection("localhost", 4555);

            Thread.Sleep(300);
            System.Console.Out.WriteLine(telnet.Read());

            telnet.WriteLine("root");
            Thread.Sleep(300);
            System.Console.Out.WriteLine(telnet.Read());

            telnet.WriteLine("root");
            Thread.Sleep(300);
            System.Console.Out.WriteLine(telnet.Read());

            Thread.Sleep(300);
            System.Console.Out.WriteLine(telnet.Read());

            return telnet;
        }
    }
}