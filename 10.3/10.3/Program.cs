using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите количество чисел: ");
            int n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Были введены некорректные значения");
                return;
            }

            Console.Write("Введите 1 число: ");
            int firstNumber = int.Parse(Console.ReadLine());

            int sum = firstNumber;
            bool isEven = firstNumber % 2 == 0;

            int i = 2;
            while (i <= n)
            {
                Console.Write("Введите " + i + " число: ");
                int current = int.Parse(Console.ReadLine());

                if (current % 2 == firstNumber % 2)
                {
                    sum += current;
                }
                else
                {
                    break;
                }
                i++;
            }

            Console.WriteLine("Сумма подряд идущих чисел: " + sum);
        }
    }
}
