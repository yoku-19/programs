using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите целое число m");
            var m = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите целое число n");
            var n = int.Parse(Console.ReadLine());

            if (IfLogicalExpressionTrue(m, n))
                Console.WriteLine("Хотя бы одно из чисел m и n положительно");
            else
                Console.WriteLine("Оба числа отрицательны");                         
        }

        static bool IfLogicalExpressionTrue(int m, int n) =>
                (m > 0) || (n > 0);
    }
}
