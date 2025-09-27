using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.TUTORIAL_3
{
    class Car
    {
        // Task 2: Private data members
        private string brand;       // Car brand name
        private string model;       // Car model
        private double price;       // Car price

        // Task 3: Public methods
        public void SetCarDetails(string b, string m, double p)
        {
            // Assign values to private members
            brand = b;
            model = m;
            price = p;
        }

        public void DisplayCarDetails()
        {
            // Display details of the car
            Console.WriteLine($"Car Brand: {brand}, Model: {model}, Price: {price}");
        }
    }

    // Task 4: Demo class with Main method
    class Demo
    {
        static void Main(string[] args)
        {
            // Task 5: Create two objects
            Car car1 = new Car();
            Car car2 = new Car();

            // Initialize car details
            car1.SetCarDetails("BMW", "X5", 65000);
            car2.SetCarDetails("Audi", "Q7", 70000);

            // Call methods using objects
            car1.DisplayCarDetails();
            car2.DisplayCarDetails();

            Console.ReadKey();
        }
    }
}
