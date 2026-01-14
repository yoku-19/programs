using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int limit = 1000000;

            for (int n = 2; n < limit; n++)
            {
                if (IsCyclicPrime(n))
                {
                    Console.WriteLine(n);
                }
            }
        }

        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

            int r = (int)Math.Sqrt(n);
            for (int i = 3; i <= r; i += 2)
            {
                if (n % i == 0) return false;
            }

            return true;
        }

        static int[] GetRotations(int n)
        {
            string s = n.ToString();
            int len = s.Length;

            int[] rotations = new int[len];

            for (int i = 0; i < len; i++)
            {
                string rotated = s.Substring(i) + s.Substring(0, i);
                rotations[i] = int.Parse(rotated);
            }

            return rotations;
        }

        static bool IsCyclicPrime(int n)
        {
            int[] rotations = GetRotations(n);

            foreach (int x in rotations)
            {
                if (!IsPrime(x))
                    return false;
            }

            return true;
        }
    }
}
