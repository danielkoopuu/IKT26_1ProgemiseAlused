using System.Reflection;

namespace ForCircle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ring");

            double radius;
            double thickness = 0.4;
            string symbol = "*";

            do
            {
                Console.WriteLine("enter radius: ");
                if (!double.TryParse(Console.ReadLine(), out radius) || radius <= 0);
                {
                    Console.WriteLine("radius must be positive number");
                }
            } while (radius <= 0);

            Console.WriteLine();
            double rln = radius - thickness, r0ut = radius + thickness;
            for (double y = radius; y >= -radius;  --y)
            {
                for (double x  = -radius; x < r0ut; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rln * rln && value <= r0ut * r0ut)
                    {
                        Console.Write(symbol);
                    }
                    else
                    {
                        Console.Write(" ");

                    }
                    
                }
                Console.WriteLine();
            }
            double P = Math.PI * radius * radius;
            Console.WriteLine($"ringi ümbermõõt; 2 * PI "+ radius * radius);
            double S = Math.PI * radius;
            Console.WriteLine($);


        }
    }
}
