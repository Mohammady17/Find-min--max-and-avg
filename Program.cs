using System;
using System.Linq;

namespace ADF
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter three numbers: (Ettention: AFTER INPUT A NUMBER CLICK ENTER!!!");
            var usernums = Convert.ToDouble(Console.ReadLine());
            var usernums1 = Convert.ToDouble(Console.ReadLine());
            var usernums2 = Convert.ToDouble(Console.ReadLine());
            double[] arraynums = {usernums, usernums1, usernums2};
            FindMinMax(arraynums);
        }
        static void FindMinMax(double[] x)
        {
            Console.WriteLine($"The maximum of numbers you entered is {x.Max()}");
            Console.WriteLine($"The minimum of numbers you entered is {x.Min()}");
            Console.WriteLine($"The average of numbers you entered is {x.Average()}");
        }
    }
}
