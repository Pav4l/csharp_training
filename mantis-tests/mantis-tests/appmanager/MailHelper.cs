using System;
using OpaqueMail.Net;

namespace mantis_tests
{
    public class MailHelper : HelperBase
    {
        public MailHelper(ApplicationManager manager) : base(manager) { }

        public String GetLastMail(AccountData account)
        {
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    // Конструкция using гарантирует, что соединение закроется автоматически
                    using (Pop3Client pop3 = new Pop3Client("localhost", 110, account.Name, account.Password, false))
                    {
                        pop3.Connect();
                        pop3.Authenticate();

                        if (pop3.GetMessageCount() > 0)
                        {
                            ReadOnlyMailMessage message = pop3.GetMessage(1);
                            string body = message.Body;
                            pop3.DeleteMessage(1);
                            return body;
                        }
                    }
                }
                catch (Exception e)
                {
                    System.Console.WriteLine("Ожидание почты: " + e.Message);
                }

                System.Threading.Thread.Sleep(3000);
            }
            return null;
        }
    }
}