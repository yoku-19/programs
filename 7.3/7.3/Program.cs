using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите позицию белого коня");
            var whiteKnightPosition = Console.ReadLine();
            Console.WriteLine("Введите позицию чёрной ладьи");
            var blackRookPosition = Console.ReadLine();


            DecodePosition(whiteKnightPosition, out int wV, out int wH);
            DecodePosition(blackRookPosition, out int bV, out int bH);

            if (whiteKnightPosition == blackRookPosition)
            {
                Console.WriteLine("Фигуры не могут стоять на одной клетке");
                return;
            }


            if (IsUnderStrikeByKnight(whiteKnightPosition, blackRookPosition))
                Console.WriteLine("Черная ладья под боем белого коня!");
            else if (IsUnderStrikeByRook(blackRookPosition, whiteKnightPosition))
                Console.WriteLine("Белый конь под боем черной ладьи!");
            else
                Console.WriteLine("Ни одна фигура не находится под боем.");
        }

        static void DecodePosition(string position, out int vert, out int hor)
        {
            vert = position[0] - 'a' + 1;
            hor = int.Parse(position[1].ToString());
        }

        static bool IsUnderStrikeByKnight(string knightPos, string targetPos)
        {
            DecodePosition(knightPos, out int kv, out int kh);
            DecodePosition(targetPos, out int tv, out int th);

            return (Math.Abs(kv - tv) == 1 && Math.Abs(kh - th) == 2)
                   || (Math.Abs(kv - tv) == 2 && Math.Abs(kh - th) == 1);
        }

        static bool IsUnderStrikeByRook(string rookPos, string targetPos)
        {
            DecodePosition(rookPos, out int rv, out int rh);
            DecodePosition(targetPos, out int tv, out int th);

            return (rv == tv) || (rh == th);
        }

    }
}