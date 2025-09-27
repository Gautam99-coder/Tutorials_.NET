using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_3
{
    class Student
    {
        // Data members
        private int enrolmentNo;
        private string name;

        // Properties
        public int EnrolmentNo
        {
            get { return enrolmentNo; }
            set { enrolmentNo = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // Constructor
        public Student(int eno, string nm)
        {
            enrolmentNo = eno;
            name = nm;
        }

        // Method to display student info
        public void Display()
        {
            Console.WriteLine($"Enrolment No: {enrolmentNo}, Name: {name}");
        }
    }

    class TestStudent
    {
        static void Main()
        {
            // Creating multiple student objects
            Student[] students = new Student[5]
            {
                new Student(101, "Gautam"),
                new Student(102, "Ram"),
                new Student(103, "Radha"),
                new Student(104, "Syam"),
                new Student(105, "Eve")
            };

            // Display all students
            foreach (var s in students)
            {
                s.Display();
            }

            Console.ReadKey();//this is 
        }
    }
}
