using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class Employee
    {
        class Employee1
        {
            //properties
            public int EmpCode { get; set; }
            public string Name { get; set; }
            public string Designation { get; set; }
            public double BasicPay { get; set; }

            //constructor
            public Employee1(int empCode,string name,string designation, double basicPay)
            {
                EmpCode = empCode;
                Name = name;
                Designation = designation;
                BasicPay = basicPay;

            }

            //Method to calculate and display pay details
            public void CalculatePay()
            {
                double HRA = 0.10 * BasicPay;
                double DA = 0.45 * BasicPay;
                double TotalPay = BasicPay + HRA + DA;

                Console.WriteLine("====================================");
                Console.WriteLine($"Employee Code : {EmpCode}");
                Console.WriteLine($"Name          : {Name}");
                Console.WriteLine($"Designation   : {Designation}");
                Console.WriteLine($"Basic Pay     : {BasicPay:C}");
                Console.WriteLine($"HRA (10%)     : {HRA:C}");
                Console.WriteLine($"DA (45%)      : {DA:C}");
                Console.WriteLine($"Total Pay     : {TotalPay:C}");
                Console.WriteLine("====================================\n");
            }
        }
        static void Main()
        {
            // Creating three employee objects
            Employee1 emp1 = new Employee1(101, "Alex patel", "Manager", 50000);
            Employee1 emp2 = new Employee1(102, "GAUTAM Bhyia", "Developer", 40000);
            Employee1 emp3 = new Employee1(103, "kripa Duba", "Analyst", 35000);

            // Display pay details for each employee
            emp1.CalculatePay();
            emp2.CalculatePay();
            emp3.CalculatePay();

            Console.ReadLine();
        }
    }
}
