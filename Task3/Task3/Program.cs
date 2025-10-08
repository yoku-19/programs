using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите x: ");
            double x = double.Parse(Console.ReadLine());

            double y = Math.Sqrt(x + 1 / Math.Sqrt(x * x + 4));

            Console.WriteLine("y = " + y);
        }
    }
}
