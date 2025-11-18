using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите натуральное число n: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Введите k (1-9): ");
            int k = int.Parse(Console.ReadLine());

            if (n <= 0 || k < 1 || k > 9)
            {
                Console.WriteLine("Были введены некорректные значения");
                return;
            }

            int count = 0;
            int number = n;

            while (number > 0)
            {
                int digit = number % 10;
                if (digit % k == 0 && digit != 0)
                {
                    count++;
                }
                number /= 10;
            }

            Console.WriteLine("Количество цифр в числе " + n + ", кратных " + k + ": " + count);
        }
    }
}
