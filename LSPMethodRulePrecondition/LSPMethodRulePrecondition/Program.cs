using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPMethodRulePrecondition
{
    class User
    {
        public virtual void SetPassword(string password)
        {
            if (password.Length < 8)
                throw new ArgumentException("Password length is less than 8");
            Console.WriteLine("Password is set succesfully (user)");
        }
    }

    class Admin : User
    {
        public override void SetPassword(string password)
        {
            if (password.Length < 6)
                throw new ArgumentException("Password Length is less than 6");
            Console.WriteLine("Password set succesfuly (Admin)");

        }
    }

    class Program {
        public static void Main(string[] args) { 


            User u = new User();
            u.SetPassword("adhya@12");
            Admin a = new Admin();
            a.SetPassword("aradhya@8");
        }
    }

}
