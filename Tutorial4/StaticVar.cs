using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class StaticVar
    {
        public static int num;

        // Public instance method to increment the static counter.
        // (Original had "public counting()" which is invalid here.)
        public void count()
        {
            num++;
        }

        // Static method to return the current value of the static counter.
        public static int getNum()
        {
            return num;
        }
        class StaticTester
        {
            static void Main()
            {
                StaticVar s = new StaticVar();

                // call instance method three times -> increments static num 3 times
                s.count();
                s.count();
                s.count();

                // Access static getter to display the current value.
                Console.WriteLine("Variable num: {0}", StaticVar.getNum());
                Console.ReadKey();
            }
        }
    }
}
