using addressbook_web_tests.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace addressbook_web_tests.tests
{
    [TestFixture]
    public class GroupModificationTests : GroupTestBase
    {

        [Test]
        public void GroupModificationTest()
        {
            EnsureGroupExists();
            GroupData newData = new GroupData("zzz");
            newData.Header = "ttt";
            newData.Footer = "qqq";

            List<GroupData> oldGroups = GroupData.GetAll();
            GroupData oldData = oldGroups[0];

            app.Group.Modify(oldData, newData);
            //app.Quit.Logout();

            List<GroupData> newGroups = GroupData.GetAll();
            Assert.AreEqual(oldGroups.Count, newGroups.Count);

            GroupData toUpdate = oldGroups.Find(g => g.Id == oldData.Id);
            toUpdate.Name = newData.Name;
            toUpdate.Header = newData.Header;
            toUpdate.Footer = newData.Footer;

            oldGroups.Sort();
            newGroups.Sort();
            Assert.AreEqual(oldGroups, newGroups);

            foreach (GroupData group in newGroups)
            {
                if (group.Id == oldData.Id)
                {
                    Assert.AreEqual(newData.Name, group.Name);
                    Assert.AreEqual(newData.Header, group.Header);
                    Assert.AreEqual(newData.Footer, group.Footer);
                }
            }
        }
    }
}
