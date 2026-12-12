using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

namespace mantis_tests
{
    [TestFixture]
    public class UnitTest : TestBase
    {
        [Test]
        public void TestMethod()
        {
            // Генерируем уникальное имя
            AccountData account = new AccountData()
            {
                Name = "Test" + GenerateRandomString(5), // например, TestX8aB2
                Password = "Test"
            };

            Assert.IsFalse(app.James.Verify(account));

            app.James.Add(account);
            Assert.IsTrue(app.James.Verify(account));

            app.James.Delete(account);
            Assert.IsFalse(app.James.Verify(account));
        }
    }
}