using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите первый член (a): ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Введите разность (d): ");
            int d = int.Parse(Console.ReadLine());

            int[] numbers = new int[10];

            for (int i = 0; i < 10; i++)
            {
                numbers[i] = a + i * d;
            }

            Console.Write("Прогрессия: ");
            ShowArray(numbers);

            Console.Write("На сколько увеличить (k): ");
            int k = int.Parse(Console.ReadLine());

            PlusK(numbers, k);
            Console.Write("После увеличения: ");
            ShowArray(numbers);

            int odd = CountOdd(numbers);
            Console.WriteLine("Нечетных чисел: " + odd);

            Console.Write("В какую степень возвести: ");
            int stepen = int.Parse(Console.ReadLine());

            int[] newNumbers = MakePower(numbers, stepen);
            Console.Write("В степени " + stepen + ": ");
            ShowArray(newNumbers);

        }

        static void ShowArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1)
                    Console.Write(", ");
            }
            Console.WriteLine();
        }

        static void PlusK(int[] arr, int k)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = arr[i] + k;
            }
        }

        static int CountOdd(int[] arr)
        {
            int count = 0;
            foreach (int num in arr)
            {
                if (num % 2 == 1)
                    count++;
            }
            return count;
        }

        static int[] MakePower(int[] arr, int power)
        {
            int[] result = new int[arr.Length];

            for (int i = 0; i < arr.Length; i++)
            {
                result[i] = 1;

                for (int j = 0; j < power; j++)
                {
                    result[i] = result[i] * arr[i];
                }
            }

            return result;
        }
    }
}
