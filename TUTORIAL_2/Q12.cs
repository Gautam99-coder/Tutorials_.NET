using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_2
{
    internal class Q12
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            Console.WriteLine("Enter element to find: ");
            int x = int.Parse(Console.ReadLine());
            bool found = false;
            foreach (int n in arr)
                if (n == x) found = true;
            Console.WriteLine(found ? 1 : 0);
        }
    }
}
