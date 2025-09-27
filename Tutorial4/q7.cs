using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class q7
    {
        sealed class A
        {
            public int x;
            public int y;
        }

        // ❌ Remove inheritance — sealed classes cannot have child classes
        // class B : A { public int z; }   <-- delete or keep B as independent class

        class SealedTest2
        {
            static void Main()
            {
                A sc = new A();
                sc.x = 110;
                sc.y = 150;

                Console.WriteLine("x = {0}, y = {1}", sc.x, sc.y);
            }
        }
    }
}
