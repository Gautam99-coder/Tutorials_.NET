using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_2
{
    internal class Q4
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first number (int): ");
            int A = int.Parse(Console.ReadLine());
            Console.Write("Enter second number (int): ");
            int B = int.Parse(Console.ReadLine());
            // Integer operations
            Console.WriteLine("Addition: {0}", A + B);
            Console.WriteLine("Subtraction: {0}", A - B);
            Console.WriteLine("Multiplication: {0}", A * B);
            Console.WriteLine("Division: {0}", (float)A / B);
            // Using float
            float fA = A, fB = B;
            Console.WriteLine("Float Addition: {0}", fA + fB);
            // Modulo, Bitwise AND, etc.
            Console.WriteLine("Modulo: {0}", A % B);
            Console.WriteLine("Bitwise AND: {0}", A & B);
            Console.WriteLine("Bitwise OR: {0}", A | B);
            // Comparison
            Console.WriteLine("A > B: {0}", A > B);
        }
    }
}
