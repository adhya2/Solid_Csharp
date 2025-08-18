using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TnterfaceSegregationPrinciple
{
    interface ITwoDimensionalShape
    {
        double Area();
    }

    interface IThreeDimensionalShape
    {
        double Area();
        double Volume();
    }

    class Square : ITwoDimensionalShape
    {
        private double s;
        public Square(double side)
        {
            this.s = side;
        }
        public double Area()
        {
            return s * s;
        }
    }
    class Rectangle : ITwoDimensionalShape 
    {
        private double l, w;
        public Rectangle(double length, double width)
        {
            this.l = length;
            this.w = width;
        }
        public double Area()
        {
            return l * w;
        }
    }

    class Cube : IThreeDimensionalShape
    {
        private double s;
        public Cube(double side)
        {
            this.s = side;
        }
        public double Area()
        {
            return s * s;
        }
        public double Volume() {
            return s * s * s;
        }

    }

    class Program
    {
        public static void Main(string[] args)
        {
            ITwoDimensionalShape square = new Square(5);
            ITwoDimensionalShape rectangle = new Rectangle(4, 6);
            IThreeDimensionalShape cube = new Cube(3);

            Console.WriteLine("Square Area: " + square.Area());
            Console.WriteLine("Rectangle Area: " + rectangle.Area());
            Console.WriteLine("Cube Area: " + cube.Area());
            Console.WriteLine("Cube Volume: " + cube.Volume());
        }
    }
}
