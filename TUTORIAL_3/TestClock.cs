using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_3
{
    class Clock
    {
        private int hour;
        private int min;
        private int sec;

        //no arguments
        public Clock()
        {
            hour = 24;
            min = 0;
            sec = 0;
        }
        public Clock(int h,int m,int s)
        {
            hour = h;
            min= m;
            sec= s;
        }
        public void Tick()
        {
            sec++;
            if (sec == 60)
            {
                sec = 0;
                min++;
                if (min==60)
                {
                    min = 0;
                    hour++;
                    if (hour == 24)
                    {
                        hour = 0;
                    }
                }
            }
        }
        public void Display()
        {
            Console.WriteLine($"{hour:D2}:{min:D2}:{sec:D2}");
        }
        public int GetHour() { return hour; }
        public int GetMin() { return min; }
        public int GetSec() { return sec; }

    }
    internal class TestClock
    {
        static void Main(string[] args)
        {
            Clock c1=new Clock();
            c1.Tick();
            c1.Display();
            c1.Display();
            Clock c2=new Clock(12,11,55);
            c2.Tick(); c2.Display();
        }
    }
}
