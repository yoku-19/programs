using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите длину ребра Октаэдра ");
            var length = double.Parse(Console.ReadLine());

            var volume = Math.Sqrt(2) / 3 * length * length * length;
            var area = 2 * Math.Sqrt(3) * length * length;

            Console.WriteLine("Объём Октаэдра равен " + volume);
            Console.WriteLine("Площадь Октаэдра равна " + area);
        }
    }
}
