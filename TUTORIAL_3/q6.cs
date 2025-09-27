using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_3
{
    internal class q6
    {
        private double length;

        public q6()
        {
            length = 10; // Missing statement-1 : initialize length
            Console.WriteLine("Object is being created, length = {0}", length);
        }

        public void setLength(double len)
        {
            length = len;
        }

        public double getLength() 
        {
            return length;
        }

        static void Main(string[] args)
        {
            q6 line = new q6();

            // first length check
            Console.WriteLine("Length of line : {0}", line.getLength());

            // set line length
            line.setLength(6);
            Console.WriteLine("Length of line : {0}", line.getLength());

            Console.ReadKey();
        }
    }
}
