using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var x = Calculate(6, 2) + Calculate(13, 5) + Calculate(21, 3);
            Console.WriteLine(Math.Round(x, 3));
        }
        static double Calculate(double a, double b) =>
            (Math.Sqrt(a) + a) / b;
    }
}