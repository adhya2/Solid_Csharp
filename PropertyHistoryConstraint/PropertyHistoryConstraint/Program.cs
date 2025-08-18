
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
            if (balance < 0)
            {
                throw new ArgumentException("The balance cannot be negative (Mssg from BankAccount)");
            }
            this.balance = balance;
        }

        public virtual void Withdraw(double amount)
        {
            if (balance - amount < 0)
                throw new InvalidOperationException("Error Insufficient Amount of Funds ");
            balance -= amount;
            Console.WriteLine("New balance is " + balance);
        }
    }

    class CheatAccountFixedDeposit : BankAccount
    {
        public CheatAccountFixedDeposit(double balance) : base(balance)
        {
            this.balance = balance;
        }

        public override void Withdraw(double amount)
        {
            if (balance - amount < 0)
                throw new InvalidOperationException(" Withdraw of Funds from Fixed Deposit not allowed");
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            
            CheatAccountFixedDeposit cheat = new CheatAccountFixedDeposit(100);
            try
            {
                cheat.Withdraw(200);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            BankAccount b = new BankAccount(100);
            b.Withdraw(50);

            BankAccount b1;
            try
            {
                b1 = new BankAccount(-10000);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
