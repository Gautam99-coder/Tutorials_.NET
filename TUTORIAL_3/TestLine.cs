using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_3
{
    class Line
    {
        private double length;   // Length of a line

        public Line()
        {
            Console.WriteLine("Object is being created, length = 10");
            length = 10;  // Missing statement-1 & 2
        }

        public void setLength(double len)
        {
            length = len;  // Missing statement-3
        }

        public double getLength()
        {
            return length;  // Missing statement-4
        }
    }

    class TestLine
    {
        static void Main(string[] args)
        {
            Line line = new Line();
            Console.WriteLine("Length of line : {0}", line.getLength());
            line.setLength(6);
            Console.WriteLine("Length of line : {0}", line.getLength());
            Console.ReadKey();
        }
    }
}
