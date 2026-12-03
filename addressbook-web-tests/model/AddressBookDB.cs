using addressbook_web_tests.model;
using LinqToDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace addressbook_web_tests.model
{
    public class AddressBookDB : LinqToDB.Data.DataConnection
    {
        public AddressBookDB() : base(ProviderName.MySql, @"server=localhost; database=addressbook; port=3306; Uid=root; Pwd=; charset=utf8; Allow Zero Datetime=true") { }

        public ITable<GroupData> Groups{ get { return this.GetTable<GroupData>(); } }

        public ITable<ContactData> Contacts{ get { return this.GetTable<ContactData>(); } }

        public ITable<GroupContactRelation> GCR{ get { return this.GetTable<GroupContactRelation>(); } }
    }
}
