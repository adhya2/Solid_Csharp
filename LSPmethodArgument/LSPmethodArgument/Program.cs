using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPmethodArgument
{
    class Parent
    {
        public virtual void Print(string mssg)
        {
            Console.WriteLine("Parent says hello to " + mssg);
        }
    }

    class Child : Parent
    {
        public override void Print(string mssg)
        {
            Console.WriteLine("Child says hello to "+ mssg);
        }
    }

    class Client {
        private Parent par;

        public Client(Parent p) {
            this.par = p;
        }

        public void printMssg() {
            par.Print("XYZ");
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            Parent p = new Parent();
            Child c = new Child();
            Client client = new Client(p);
            client.printMssg();
            Client client2 = new Client(c);
            client2.printMssg();
        }
    }

}
