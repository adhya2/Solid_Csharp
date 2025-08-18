using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPexceptionRule
{
     class Parent
    {
        public virtual void GetValue()
        {
            throw new ArgumentException("Parent error");  
        }
    }

    class Child : Parent
    {
        public override void GetValue()
        {
            throw new ArgumentOutOfRangeException("Child error");
        }
    }

    class Client
    {
        private Parent p;

        public Client(Parent pr)
        {
            this.p = pr;
        }

        public void TakeValue()
        {
            try
            {
                p.GetValue();
            }
            catch (ArgumentException e) {
                Console.WriteLine("Logic exception occurred: " + e.Message);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Parent parent = new Parent();
            Child child = new Child();

            Client client1 = new Client(parent);
            Console.WriteLine("Option 1:");
            client1.TakeValue();

            Client client2 = new Client(child);
            Console.WriteLine("Option 2:");
            client2.TakeValue();
        }
    }
}


/*
 System.Exception
│
├── System.SystemException
│   │
│   ├── System.ArgumentException   <-- Parent throws this
│   │   ├── System.ArgumentNullException
│   │   └── System.ArgumentOutOfRangeException  <-- Child (valid) throws this
│   │
│   ├── System.InvalidOperationException  <-- Child (invalid) throws this
│   │
│   ├── System.NullReferenceException
│   ├── System.IndexOutOfRangeException
│   └── System.DivideByZeroException
│
└── (Other non-system exceptions…)

 */