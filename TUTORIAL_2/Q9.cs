using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_2
{
    internal class Q9
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 2, 1, 4 };
            FindUniqueNumbers(arr);
        }
        static void FindUniqueNumbers(int[] arr)
        {
            int xor = 0;
            foreach (int num in arr) xor ^= num;
            int setBit = xor & -xor;
            int x = 0, y = 0;
            foreach (int num in arr)
            {
                if ((num & setBit) != 0)
                    x ^= num;
                else
                    y ^= num;
            }
            Console.WriteLine($"{x} {y}");
        }
    }
}
