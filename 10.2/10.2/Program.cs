using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите количество студентов: ");
            int n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Были введены некорректные значения");
                return;
            }

            double totalHeight = 0;
            int i = 1;
            while (i <= n)
            {
                Console.Write("Введите рост студента " + i + " (в см): ");
                int height = int.Parse(Console.ReadLine());
                totalHeight += height;
                i++;
            }

            double averageHeight = totalHeight / n;
            Console.WriteLine("Средний рост студентов: " + averageHeight + " см");
        }
    }
}
