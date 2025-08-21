using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_2
{
    internal class Q13
    {
        static void Main(string[] args)
        {
            int[] notes = { 2000, 500, 200, 100, 50, 20, 10, 5, 2, 1 };
            int[] counts = new int[notes.Length];
            Console.Write("Enter amount: ");
            int amt = int.Parse(Console.ReadLine());
            for (int i = 0; i < notes.Length; i++)
            {
                counts[i] = amt / notes[i];
                amt = amt % notes[i];
            }
            Console.Write("Notes of Rs.2000 = {0} Notes of Rs.500 = {1} Notes of Rs.200 = {2}\n",
            counts[0], counts[1], counts[2]);
            Console.Write("Notes of Rs.20 = {0} Notes of Rs.10 = {1} Notes of Rs.5 = {2}\n",
            counts[5], counts[6], counts[7]);
            Console.Write("Notes of Rs.2 = {0} Notes of Rs.1 = {1}\n", counts[8], counts[9]);
        }
    }
}
