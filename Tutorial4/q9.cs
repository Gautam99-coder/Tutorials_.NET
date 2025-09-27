using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class q9
    {
        public static void Main()
        {
            try
            {
                int x = 0;
                int div = 100 / x; // this will throw DivideByZeroException
                Console.WriteLine("Result: " + div);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                Console.WriteLine("Exception details: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Execution of try-catch-finally is complete.");
            }
        }
    }
}
