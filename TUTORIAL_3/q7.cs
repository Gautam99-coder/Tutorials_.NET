using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_3
{
    internal class q7
    {
        class student
        {
            //private data members
            private int enrolmentNo;
            private string name;

            //public properties (Encapsulation)
            public int EnrolmentNo
            {
                get { return enrolmentNo; }
                set
                {
                    if(value > 0)
                    {
                        enrolmentNo = value;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Enrolment Number.");
                    }
                }
            }
            public string Name
            {
                get { return name; }
                set
                {
                    if (!string.IsNullOrEmpty(name))
                    {
                        name = value;
                    }
                    else
                    {
                        Console.WriteLine("Name cannot be empty.");
                    }
                }
            }
            public student()
            {
                enrolmentNo = 0;
                name = "unknown";
            }
            public student(int enrolmentNo,string name)
            {
                EnrolmentNo = enrolmentNo;
                Name = name;
            }
            public void DisplayInfo()
            {
                Console.WriteLine($"Enrolment No: {EnrolmentNo}, Name: {Name}");
            }
            static void Main()
            {
                //using default constructor
                student s1 = new student();
                s1.DisplayInfo();

                //using parameterized constructor
                student s2 = new student(2,"gautam");
                s2.DisplayInfo();

                //using properties to set values
                student s3 = new student();
                s3.EnrolmentNo = 1;
                s3.name = "Karina";
                s3.DisplayInfo();

                //example of invalid data
                s3.enrolmentNo = -2;
                s3.name = "";
            }
        }
    }
}
