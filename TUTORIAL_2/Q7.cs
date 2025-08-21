using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_2
{
    internal class Q7
    {
         public void swap(ref int x, ref int y)
         {
            int temp;
            temp = x;
            x = y;
            y = temp;
         }
        static void Main(string[] args)
        {
            Q7 n = new Q7();
            int a = 100;
            int b = 200;
            Console.WriteLine("Before swap, value of a : {0}", a);
            Console.WriteLine("Before swap, value of b : {0}", b);
            n.swap(ref a, ref b);
            Console.WriteLine("After swap, value of a : {0}", a);
            Console.WriteLine("After swap, value of b : {0}", b);
            Console.ReadLine();
        }
    }
}
