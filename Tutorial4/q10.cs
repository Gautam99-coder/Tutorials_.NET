using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class q10
    {
        // Custom exception class
        class MyException : Exception
        {
            // Constructor
            public MyException(string str) : base(str)   // pass message to base Exception
            {
                Console.WriteLine("User defined exception");
            }
        }

        class MyClient
        {
            public static void Main()
            {
                try
                {
                    // Throw user-defined exception
                    throw new MyException("my exception generated.");
                }
                catch (Exception e)
                {
                    // Print exception message
                    Console.WriteLine("Exception caught here: " + e.Message);
                }

                // This will execute after try-catch
                Console.WriteLine("LAST STATEMENT");
            }
        }

    }
}
