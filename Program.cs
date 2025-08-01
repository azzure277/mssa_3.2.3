using System;

namespace mssa_3._2._3
{
    public class Circle
    {
        public double Radius { get; }

        public Circle(double radius)
        {
            Radius = radius; //// radus = radius /  radius 
        }

        public double Area => Math.PI * Radius * Radius;

        /// Overload + operator to add areas of two circles
        public static double operator +(Circle c1, Circle c2)
        {
            return c1.Area + c2.Area;
        }

        /// Overload - operator to get area difference of two circles
        public static double operator -(Circle c1, Circle c2) 
        {
            return Math.Abs(c1.Area - c2.Area);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter radius of first circle: ");
            double r1 = double.Parse(Console.ReadLine()!);

            Console.Write("Enter radius of second circle: ");
            double r2 = double.Parse(Console.ReadLine()!);

            var circle1 = new Circle(r1);
            var circle2 = new Circle(r2);

            double areaSum = circle1 + circle2;
            double areaDiff = circle1 - circle2;

            Console.WriteLine($"Sum of areas: {areaSum:F2}");
            Console.WriteLine($"Difference of areas: {areaDiff:F2}");
        }
    }
}
