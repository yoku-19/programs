using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите a: ");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите b: ");
            int b = int.Parse(Console.ReadLine());

            if (a <= 0 || a > b)
            {
                Console.WriteLine("Были введены некорректные значения");
                return;
            }

            long sum = 0;
            int i = a;
            while (i <= b)
            {
                sum += i * i * i;
                i++;
            }

            Console.WriteLine("Сумма кубов чисел от " + a + " до " + b + " равна " + sum);
        }
    }
}
