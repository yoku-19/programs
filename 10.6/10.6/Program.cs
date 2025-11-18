using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите b: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Введите n: ");
            int n = int.Parse(Console.ReadLine());

            if (a >= b)
            {
                Console.WriteLine("Были введены некорректные значения");
                return;
            }

            Console.WriteLine("Числа с суммой делителей " + n + ":");

            int current = a;
            while (current <= b)
            {
                int sum = 0;
                int divider = 1;

                while (divider <= current)
                {
                    if (current % divider == 0)
                    {
                        sum += divider;
                    }
                    divider++;
                }

                if (sum == n)
                {
                    Console.WriteLine(current);
                }

                current++;
            }
        }
    }
}
