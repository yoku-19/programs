using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12._0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int m = 0, n = 0;

            while (true)
            {
                Console.WriteLine("Введите через пробел два натуральных числа n и m от 5 до 20");
                Console.WriteLine("(Enter - отказ от ввода)");
                var input = Console.ReadLine();

                if (input == string.Empty)
                    return;

                var strings = input.Split();

                if (strings.Length == 2 && int.TryParse(strings[0], out m) &&
                    int.TryParse(strings[1], out n) && 5 <= m && m <= 20 &&
                    5 <= n && n <= 20)
                    break;
                else
                {
                    Console.WriteLine("Ошибка ввода");
                    continue;
                }
            }

            var matrix = new int[m, n];
            var rnd = new Random();

            for (int i = 0; i < matrix.GetLength(0); i++)
                for (int j = 0; j < matrix.GetLength(1); j++)
                    matrix[i, j] = rnd.Next(0, 100);

            Console.WriteLine();
            PrintTable(matrix);
            Console.WriteLine();

            
            Console.Write("Введите число для поиска в массиве: ");
            int x;
            if (!int.TryParse(Console.ReadLine(), out x))
            {
                Console.WriteLine("Некорректное число");
                return;
            }

            int rowIndex, colIndex;
            bool found = FindElement(matrix, x, out rowIndex, out colIndex);

            if (found)
                Console.WriteLine($"Элемент {x} найден: строка {rowIndex}, столбец {colIndex}");
            else
                Console.WriteLine($"Элемент {x} в массиве отсутствует");

            Console.WriteLine();

            
            var maxValues = GetRowMaxValues(matrix);
            for (int i = 0; i < maxValues.Length; i++)
                Console.WriteLine($"Строка {i}: максимальный элемент = {maxValues[i]}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        static void PrintTable(int[,] table)
        {
            for (int i = 0; i < table.GetLength(0); i++)
            {
                for (int j = 0; j < table.GetLength(1); j++)
                    Console.Write($"{table[i, j],3} ");
                Console.WriteLine();
            }
        }

        
        static bool FindElement(int[,] table, int value, out int rowIndex, out int colIndex)
        {
            for (int i = 0; i < table.GetLength(0); i++)
            {
                for (int j = 0; j < table.GetLength(1); j++)
                {
                    if (table[i, j] == value)
                    {
                        rowIndex = i;
                        colIndex = j;
                        return true;
                    }
                }
            }

            rowIndex = -1;
            colIndex = -1;
            return false;
        }

        
        static int[] GetRowMaxValues(int[,] table)
        {
            int rows = table.GetLength(0);
            int cols = table.GetLength(1);
            int[] result = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                int max = table[i, 0];
                for (int j = 1; j < cols; j++)
                {
                    if (table[i, j] > max)
                        max = table[i, j];
                }
                result[i] = max;
            }

            return result;
        }

    }
}
