using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertyRuleClassInvariant
{
    class BankAccount
    {
        protected double balance;
        public BankAccount(double balance)
        {
            if(balance < 0)
            {
                throw new ArgumentException("The balance cannot be negative");
            }
            this.balance = balance;
        }

        public virtual void Withdraw(double amount)
        {
            if (balance - amount < 0)
                throw new InvalidOperationException("Error Insufficient Amount of Funds ");
            balance -= amount;
            Console.WriteLine("New balance is "+ balance);  
        }
    }

    class CheatAccount : BankAccount
    {
        public CheatAccount(double balance) : base(balance)
        {   
            this.balance = balance;
        }

        public override void Withdraw(double amount)
        {
            //if (balance - amount < 0)
            //    throw new InvalidOperationException(" Error Insufficient Amount of Funds ");
            balance -= amount;
            Console.WriteLine("New balance is " + balance);
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            //BankAccount b = null;
            //try {
            //    b = new BankAccount(-100);
            //}
            //catch(ArgumentException e)
            //{
            //    Console.WriteLine(e.Message);
            //}
            //b = new BankAccount(1000);
            //try
            //{
            //    b.Withdraw(200);
            //}
            //catch (InvalidOperationException e)
            //{
            //    Console.WriteLine(e.Message);
            //}
            CheatAccount cheat = new CheatAccount(100);
            cheat.Withdraw(200); // balance goes negative breaks class invariant rule
        }
    }
 }
