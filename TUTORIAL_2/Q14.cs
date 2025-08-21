using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_2
{
    internal class Q14
    {
        static void Main(string[] args)
        {
            Console.Write("Marks in Maths: "); int m = int.Parse(Console.ReadLine());
            Console.Write("Marks in Physics: "); int p = int.Parse(Console.ReadLine());
            Console.Write("Marks in Chemistry: "); int c = int.Parse(Console.ReadLine());
            int total = m + p + c;
            if (m >= 65 && p >= 55 && c >= 50 && (total >= 180 || m + p >= 140))
                Console.WriteLine("The candidate is eligible for admission.");
            else
                Console.WriteLine("The candidate is not eligible for admission.");
        }
    }
}
