using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class q5
    {
        public class A // base class
        {
            public A(int value)
            {
                // Executes some code in the constructor.
                Console.WriteLine("Base constructor A()");
            }
        }

        public class B : A // derived class
        {
            public B(int value) : base(value)
            {
                // The base constructor is called first.
                // ... Then this code is executed.
                Console.WriteLine("Derived constructor B()");
            }
        }
         static void Main(string[]args)
         {
             // Use 'new' to call constructors
              A a = new A(0);   // fixed
              B b = new B(1);   // fixed

             // Keep console open if running outside an IDE (optional)
            // Console.ReadLine();
        }
    }
}
