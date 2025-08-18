using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Solid_SRP
{

    public class Product
    {
        public int price { get; set; }
        public string name { get; set; }
        public Product(string name, int price)
        {
            this.price = price;
            this.name = name;
        }
    }

    public class ShoppingCart
    {
        private List<Product> p = new List<Product>();

        public void addProduct(Product pro)
        {
            p.Add(pro);

        }
        public List<Product> getProduct()
        {
            return p;
        }

        public double calculateTotal()
        {
            double total = 0;
            foreach (Product pr in p)
            {
                total += pr.price;
            }
            return total;
        }
    }

    class ShoppingCartPrinter
    {
        ShoppingCart c1;

        public ShoppingCartPrinter(ShoppingCart c)
        {
            this.c1 = c;
        }

        public void printInvoice()
        {
            Console.WriteLine("The Invoice of the Shopping Cart is Shown Below :-");
            foreach (var cp in c1.getProduct())
            {
                Console.WriteLine($"{cp.name} and it's cost is {cp.price}");
            }
            Console.WriteLine("\nThe Total price of the cart is " + c1.calculateTotal());
        }
    }

    class ShoppingCartStorage
    {
        private ShoppingCart c1;

        public ShoppingCartStorage(ShoppingCart c)
        {
            this.c1 = c;
        }

        public void saveToDatabase()
        {
            Console.WriteLine("Saving the data of the shopping Cart to the database");
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            ShoppingCart c = new ShoppingCart();

            Product p1 = new Product("Laptop", 50000);
            Product p2 = new Product("Mouse", 2000);

            c.addProduct(p1);
            c.addProduct(p2);

            double t = c.calculateTotal();
            Console.WriteLine("From ShoppingCart class the total directly is " + t);
            Console.WriteLine();

            ShoppingCartPrinter printer = new ShoppingCartPrinter(c);
            printer.printInvoice();
            Console.WriteLine();

            ShoppingCartStorage db = new ShoppingCartStorage(c);
            db.saveToDatabase();


            Console.ReadLine();
        }

    }



}
