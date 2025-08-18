using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjectionPrinciple
{
    public interface IDatabase
    {
        void Save(String data);
    }

    public class MySQLDatabase : IDatabase
    {
        public void Save(string data)
        {
            Console.WriteLine($"Executing SQL Query: Saving data in SQL, thanks {data}");
        }
    }

    public class MongoDatabase : IDatabase
    {
        public void Save(string data)
        {
            Console.WriteLine($"Executing Mongo Query: Saving data in Mongo thanks {data}");
        }
    }

    public class UserService
    {
        private IDatabase db;
        public UserService(IDatabase idb) { 
            this.db = idb;
        }

        public void StoreUser(string data)
        {
            db.Save(data);
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            MySQLDatabase sqldb = new MySQLDatabase();
            MongoDatabase mongodb = new MongoDatabase();
            UserService u1 = new UserService(sqldb);
            u1.StoreUser("Rohan");
            UserService u2 = new UserService(mongodb);
            u1.StoreUser("Rishi");
        }
    }
}
