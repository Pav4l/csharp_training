using OpenQA.Selenium;
using System;
using System.Text;
using System.IO;
using NUnit.Framework;

namespace mantis_tests
{
    public abstract class TestBase
    {
        public static bool PERFORM_LONG_UI_CHECKS = true;
        protected ApplicationManager app;

        [OneTimeSetUp]
        public void SetupApplicationManager()
        {
            app = ApplicationManager.GetInstance();
        }

        public static Random rnd = new Random();
        private const string SafeChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public static string GenerateRandomString(int max)
        {
            int l = Math.Max(1, Convert.ToInt32(rnd.NextDouble() * max));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < l; i++)
            {
                builder.Append(SafeChars[rnd.Next(SafeChars.Length)]);
            }
            return builder.ToString();
        }

        public static string FilePath(string fileName)
        {
            return Path.Combine(
                Path.GetDirectoryName(typeof(TestBase).Assembly.Location),
                fileName);
        }
    }

    [SetUpFixture]
    public class GlobalTeardown
    {
        [OneTimeTearDown]
        public void RunOnceAfterAllTests()
        {
            ApplicationManager.StopCurrentThread();
        }
    }
}