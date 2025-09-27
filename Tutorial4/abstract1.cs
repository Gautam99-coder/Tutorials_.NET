using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class abstract1
    {
        abstract class Test
        {
            protected int a;

            public abstract void A();

        }
        class Example1: Test
        {
            public override void A()
            {
                Console.WriteLine("Example1.A");
                base.a++;
            }
        }
        class Example2 : Test
        {
            public override void A()
            {
                Console.WriteLine("Example2.A");
                base.a--;   // now valid because 'a' is protected
            }
        }

        static void Main(string [] args)
        {
            Test test1 = new Example1();
            test1.A();

            // Reference Example2 through Test type.
            Test test2 = new Example2();
            test2.A();
        }
    }
}
