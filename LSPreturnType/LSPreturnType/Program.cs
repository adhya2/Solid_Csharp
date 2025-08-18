using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPreturnType
{
    class Animal
    {
        //something
    }

    class Dog : Animal {
        //something
    }

    class Parent
    {
        public virtual Animal GetAnimal()
        {
            Console.WriteLine("Parent class here");
            return new Animal();
        }
    }

    class Child : Parent {
        public override Animal GetAnimal()
        {
            Console.WriteLine("Child class here");
            return new Animal();
        }
    }

    class Client
    {
        Parent p;
        public Client(Parent pr)
        {
            this.p = pr;
        }
        public void choose()
        {
            p.GetAnimal();
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            Parent p = new Parent();
            Child c = new Child();
            Client client = new Client(p);
            Console.WriteLine("Option 1");
            client.choose();
            Client client1 = new Client(c);
            Console.WriteLine("Option 2");
            client1.choose();
        }
    }
}
