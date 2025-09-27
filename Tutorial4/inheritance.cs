using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorials_23SOEIT11603_GAUTAM.Tutorial4
{
    internal class inheritance
    {
// Task 1: Base class - Vehicle 
class Vehicle
    {
        // Private field: only accessible inside this class.
        private string vin;             // Vehicle Identification Number (sensitive/internal)

        // Protected field: accessible in this class and in derived classes.
        protected int maxSpeed;         // maximum speed for the vehicle (km/h)

        // Public field: accessible anywhere.
        public string Brand;            // brand name (e.g., "Toyota")

        // Constructor: initialize vehicle base properties.
        public Vehicle(string brand, int maxSpeed, string vin)
        {
            this.Brand = brand;
            this.maxSpeed = maxSpeed;
            this.vin = vin;
        }

        // Task 3: Public methods to work on defined data members
        public string GetVIN()
        {
            return vin;
        }
        public void ShowVehicleInfo()
        {
            Console.WriteLine("Brand: " + Brand);
            Console.WriteLine("Max Speed: " + maxSpeed + " km/h");
            Console.WriteLine("VIN: " + GetVIN());
        }
        public void Honk()
        {
            Console.WriteLine(Brand + " goes: Beep beep!");
        }
    }
    // Task 4: Derived class - Car (inherits from Vehicle)
    class Car : Vehicle
    {
        // Task 5: Add data members with different access modifiers.
        private double trunkCapacity;   // in cubic meters
        protected string fuelType;      // e.g., "Petrol" or "Diesel"
        public string Model;            // e.g., "Corolla"
        public Car(string brand, string model, int maxSpeed, string vin, string fuelType, double trunkCapacity)
            : base(brand, maxSpeed, vin) // initialize Vehicle part
        {
            this.Model = model;
            this.fuelType = fuelType;
            this.trunkCapacity = trunkCapacity;
        }

        // Task 6: Methods to work on Car members.

        public void ShowCarInfo()
        {
            Console.WriteLine("----- Car Info -----");
        
            Console.WriteLine("Brand: " + Brand);
  
            Console.WriteLine("Model: " + Model);

            Console.WriteLine("Max Speed (inherited): " + maxSpeed + " km/h");

            Console.WriteLine("Fuel Type: " + fuelType);

            Console.WriteLine("Trunk Capacity: " + trunkCapacity + " cubic meters");

            Console.WriteLine("VIN (from base): " + GetVIN());
        }

        public void StartEngine()
        {
            Console.WriteLine(Brand + " " + Model + " engine started. (Fuel: " + fuelType + ")");
        }


        public void Drive(int desiredSpeed)
        {
            if (desiredSpeed <= 0)
            {
                Console.WriteLine("Please enter a positive speed.");
                return;
            }

            if (desiredSpeed > maxSpeed)
            {
                Console.WriteLine("Requested speed " + desiredSpeed + " exceeds max speed of " + maxSpeed +
                                  ". Limiting to " + maxSpeed + " km/h.");
                desiredSpeed = maxSpeed;
            }
            Console.WriteLine(Brand + " " + Model + " is driving at " + desiredSpeed + " km/h.");
        }

        public void SetTrunkCapacity(double capacity)
        {
            if (capacity < 0)
            {
                Console.WriteLine("Trunk capacity cannot be negative.");
                return;
            }
            trunkCapacity = capacity;
        }
        public double GetTrunkCapacity()
        {
            return trunkCapacity;
        }
    }

    class Demo
    {
        static void Main(string[]args)
        {
            // Create first car object (object 1)
            Car car1 = new Car(
                brand: "Toyota",
                model: "Corolla",
                maxSpeed: 180,
                vin: "JTDBR32E720123456",
                fuelType: "Petrol",
                trunkCapacity: 0.47
            );

            // Create second car object (object 2)
            Car car2 = new Car(
                brand: "Honda",
                model: "Civic",
                maxSpeed: 200,
                vin: "2HGFG1B83FH512345",
                fuelType: "Petrol",
                trunkCapacity: 0.45
            );

            // Call methods on car1 - demonstrating inherited + own methods
            Console.WriteLine("Info for car1:");
            car1.ShowCarInfo();     // shows both inherited and car-specific data
            car1.Honk();            // inherited method
            car1.StartEngine();     // car-specific
            car1.Drive(150);        // uses inherited protected member maxSpeed
            Console.WriteLine();

            // Call methods on car2
            Console.WriteLine("Info for car2:");
            car2.ShowCarInfo();
            car2.Honk();
            car2.StartEngine();
            car2.Drive(220);        // attempts speed beyond max => logic will cap it
            Console.WriteLine();

            // Additional demonstration of modifying private car field via public method
            Console.WriteLine("Updating trunk capacity for car2 (set to 0.6)...");
            car2.SetTrunkCapacity(0.6);
            Console.WriteLine("Car2 trunk capacity now: " + car2.GetTrunkCapacity() + " cubic meters");

            // Keep console open (uncomment if running outside IDE that auto-closes)
            // Console.ReadLine();
            }
        }

    }
}
