using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class q8
    {
        class X
        {
            // Make methods public so Main can call them.
            public virtual void F() { Console.WriteLine("X.F"); }
            public virtual void F2() { Console.WriteLine("X.F2"); }
        }

        class Y : X
        {
            // Seal F so derived classes cannot override it further.
            public sealed override void F() { Console.WriteLine("Y.F"); }
            public override void F2() { Console.WriteLine("Y.F2"); }
        }

        class Z : Y
        {
            // Can't override F() here because Y sealed it.
            // Override F2() is fine.
            public override void F2() { Console.WriteLine("Z.F2"); }
        }

        class SealedMethodTest
        {
            static void Main()
            {
                X Obj1 = new X();
                Obj1.F();
                Obj1.F2();     // fixed: call F2 on Obj1

                Y Obj2 = new Y();
                Obj2.F();
                Obj2.F2();

                Z Obj3 = new Z();
                Obj3.F();      // calls Y.F because F was sealed in Y
                Obj3.F2();     // calls Z.F2 (overridden)
            }
        }
    }
}
