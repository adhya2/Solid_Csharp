using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSP_solid
{
    abstract class DepositOnlyAccount
    {
        public abstract void deposit(double amount);
    }

    abstract class WithdrawableAccount : DepositOnlyAccount
    {
        public abstract void withdraw(double amount);
    }

    class SavingAccount : WithdrawableAccount
    {
        double balance = 0;
        
        public override void deposit(double amount)
        {
            balance += amount;
            Console.WriteLine($"New balance update after deposit in Saving Account is {balance}");
        }

        public override void withdraw(double amount)
        {
            if (balance > 0) { 
                balance -= amount; ;
                Console.WriteLine($"New balance update after withdrawing from Saving Account is {balance}");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Insufficient balance in the Account");
                Console.WriteLine();
            }
        }
    }

    class CurrentAccount : WithdrawableAccount { 
        double balance = 0;
        public override void deposit(double amount)
        {
            balance += amount;
            Console.WriteLine($"New balance update after deposit in Current Account is {balance}");
        }

        public override void withdraw(double amount)
        {
            if (balance > 0)
            {
                balance -= amount; ;
                Console.WriteLine($"New balance update after withdrawing from Current Account is {balance}");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Insufficient balance in the Account");
                Console.WriteLine();
            }
        }
    }

    class FixedDeposit : DepositOnlyAccount {
        double balance = 0;
        public override void deposit(double amount)
        {
            balance += amount;
            Console.WriteLine($"New balance update after deposit in fixed Account is {balance}");
        }
    }

    class Client
    {
        List<WithdrawableAccount>wAcc = new List<WithdrawableAccount>(); //to store type of account
        List<DepositOnlyAccount>dAcc = new List<DepositOnlyAccount>();

        public Client(List<WithdrawableAccount> withdrawAcc, List<DepositOnlyAccount> depositAcc)
        {
            this.wAcc = withdrawAcc;
            this.dAcc = depositAcc;
        }

        public void processTransactions()
        {
            foreach(var acc in wAcc)
            {
                acc.deposit(10000);
                acc.withdraw(100);
            }
            foreach(var acc in dAcc)
            {
                acc.deposit(10000);
            }
        }

    }

    class Program { 
        public static void Main(String[] args) {
            List<WithdrawableAccount> withdrawAcc = new List<WithdrawableAccount>();
            List<DepositOnlyAccount> depositAcc = new List<DepositOnlyAccount>();

            SavingAccount sa = new SavingAccount();
            CurrentAccount ca = new CurrentAccount();
            FixedDeposit fd = new FixedDeposit();

            withdrawAcc.Add(sa);
            withdrawAcc.Add(ca);
            withdrawAcc.Add(sa);
            withdrawAcc.Add(sa);
            withdrawAcc.Add(sa);
            withdrawAcc.Add(ca);

            depositAcc.Add(fd);
            depositAcc.Add(fd);
            depositAcc.Add(ca);
            depositAcc.Add(ca);
            depositAcc.Add(sa);
            depositAcc.Add(sa);

            Client c = new Client(withdrawAcc, depositAcc);
            c.processTransactions();
        }
    }




}
