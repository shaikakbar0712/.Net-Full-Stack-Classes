
using System;

namespace VehicleRentalSystem
{
    public class Vehicle
    {
        // Instance Fields
        private int vehicleId;
        private string vehicleName;
        private string registrationNumber;
        private decimal rentalPricePerDay;
        private bool isAvailable;

        // Static Fields
        public static string companyName;
        public static int totalVehicles;
        public static int totalBookings;
        public static decimal totalRevenue;

        private static int nextVehicleId = 1000;

        // Constant Fields
        public const decimal GST_RATE = 18m;
        public const int MAX_RENTAL_DAYS = 30;

        // Readonly Field
        public readonly DateTime registrationDate;

        // Auto-Implemented Properties
        public string VehicleName { get; set; }
        public string VehicleColor { get; set; }

        // Read-Only Property
        public int VehicleId
        {
            get { return vehicleId; }
        }

        // Init-Only Property
        public string RegistrationNumber
        {
            get { return registrationNumber; }
            init { registrationNumber = value; }
        }

        // Read-Write Property
        public decimal RentalPricePerDay
        {
            get { return rentalPricePerDay; }
            set
            {
                if (value > 0)
                    rentalPricePerDay = value;
                else
                    Console.WriteLine("Rental price must be greater than zero.");
            }
        }

        public bool IsAvailable
        {
            get { return isAvailable; }
            set { isAvailable = value; }
        }

        // Static Constructor
        static Vehicle()
        {
            companyName = "Akbar Vehicle Rentals";
            totalVehicles = 0;
            totalBookings = 0;
            totalRevenue = 0;

            Console.WriteLine("Vehicle Static Constructor Executed.");
        }

        // Parameterless Constructor
        public Vehicle() : this(0, "Default Vehicle")
        {
            Console.WriteLine("Parameterless Constructor Executed.");
        }

        // Two Parameter Constructor
        public Vehicle(int vehicleId, string vehicleName)
            : this(vehicleId, vehicleName, 100m)
        {
            Console.WriteLine("Two Parameter Constructor Executed.");
        }

        // Three Parameter Constructor
        public Vehicle(int vehicleId, string vehicleName,
            decimal rentalPricePerDay)
            : this(vehicleId, vehicleName, rentalPricePerDay, "NOT-ASSIGNED")
        {
            Console.WriteLine("Three Parameter Constructor Executed.");
        }

        // Four Parameter Constructor
        public Vehicle(int vehicleId, string vehicleName,
            decimal rentalPricePerDay, string registrationNumber)
        {
            this.vehicleId = vehicleId;
            this.vehicleName = vehicleName;
            this.VehicleName = vehicleName;

            this.rentalPricePerDay =
                rentalPricePerDay > 0 ? rentalPricePerDay : 100m;

            this.RegistrationNumber = registrationNumber;
            this.isAvailable = true;
            this.registrationDate = DateTime.Now;

            totalVehicles++;

            Console.WriteLine("Four Parameter Vehicle Constructor Executed.");
        }

        // Copy Constructor
        public Vehicle(Vehicle existingVehicle)
            : this(existingVehicle, GenerateVehicleId())
        {
        }

        // Private Constructor Used by Copy Constructor
        private Vehicle(Vehicle existingVehicle, int newId)
            : this(newId, existingVehicle.VehicleName,
                  existingVehicle.RentalPricePerDay, "COPY-" + newId)
        {
            this.VehicleColor = existingVehicle.VehicleColor;

            Console.WriteLine("Copy Constructor Executed.");
        }

        // Generate Unique Vehicle ID
        public static int GenerateVehicleId()
        {
            nextVehicleId++;
            return nextVehicleId;
        }

        // Static Methods
        public static void DisplayCompanyDetails()
        {
            Console.WriteLine("\nCompany Name: " + companyName);
            Console.WriteLine("GST Rate: " + GST_RATE + "%");
            Console.WriteLine("Maximum Rental Days: " + MAX_RENTAL_DAYS);
        }

        public static void DisplayStatistics()
        {
            Console.WriteLine("\n========== COMPANY STATISTICS ==========");
            Console.WriteLine("Total Vehicles : " + totalVehicles);
            Console.WriteLine("Total Bookings : " + totalBookings);
            Console.WriteLine("Total Revenue  : Rs. " + totalRevenue);
        }

        public static decimal CalculateGST(decimal amount)
        {
            return amount * GST_RATE / 100;
        }

        public static bool ValidateRentalDays(int days)
        {
            return days > 0 && days <= MAX_RENTAL_DAYS;
        }

        // Non-Static Methods
        public virtual void DisplayVehicleDetails()
        {
            Console.WriteLine("\n========== VEHICLE DETAILS ==========");
            Console.WriteLine("Vehicle ID          : " + this.vehicleId);
            Console.WriteLine("Vehicle Name        : " + this.vehicleName);
            Console.WriteLine("Registration Number : " + this.registrationNumber);
            Console.WriteLine("Rental Price/Day    : Rs. " + this.rentalPricePerDay);
            Console.WriteLine("Registration Date   : " + this.registrationDate);
            Console.WriteLine("Availability        : " +
                (this.isAvailable ? "Available" : "Rented"));
            Console.WriteLine("Vehicle Color       : " + this.VehicleColor);
        }

        // Demonstrating this to access a current object method
        public void DisplayCurrentVehicleDetails()
        {
            this.DisplayVehicleDetails();
        }

        public void RentVehicle()
        {
            this.isAvailable = false;
        }

        public void ReturnVehicle()
        {
            this.isAvailable = true;
        }

        public virtual decimal CalculateRental(int days)
        {
            return this.rentalPricePerDay * days;
        }

        public void UpdateRentalPrice(decimal price)
        {
            this.RentalPricePerDay = price;
        }

        // in Parameter
        public void DisplayRentalPrice(in decimal price)
        {
            Console.WriteLine("Rental Price: Rs. " + price);

            // price = 500m; // Not allowed because it is an in parameter.
        }

        // out Parameters
        public static void CalculateRentalBill(
            decimal price,
            int days,
            out decimal baseAmount,
            out decimal gstAmount,
            out decimal finalAmount)
        {
            baseAmount = price * days;
            gstAmount = CalculateGST(baseAmount);
            finalAmount = baseAmount + gstAmount;
        }

        // params Parameter
        public static decimal CalculateTotalAdditionalCharges(
            params decimal[] charges)
        {
            decimal total = 0;

            foreach (decimal charge in charges)
                total += charge;

            return total;
        }
    }
}
