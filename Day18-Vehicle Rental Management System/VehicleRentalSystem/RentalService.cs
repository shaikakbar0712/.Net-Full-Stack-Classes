
using System;
using System.Collections.Generic;

namespace VehicleRentalSystem
{
    public class RentalService
    {
        public List<Vehicle> vehicles = new List<Vehicle>();
        public List<Customer> customers = new List<Customer>();
        public List<Rental> bookings = new List<Rental>();

        private int nextBookingId = 1000;

        // Add Vehicle
        public void AddVehicle(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
            Console.WriteLine("Vehicle Added Successfully!");
        }

        // Add Customer
        public void AddCustomer(Customer customer)
        {
            customers.Add(customer);
            Console.WriteLine("Customer Added Successfully!");
        }

        // Display All Vehicles
        public void DisplayAllVehicles()
        {
            if (vehicles.Count == 0)
            {
                Console.WriteLine("No vehicles found.");
                return;
            }

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayVehicleDetails();
            }
        }

        // Display Available Vehicles
        public void DisplayAvailableVehicles()
        {
            bool found = false;

            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.IsAvailable)
                {
                    vehicle.DisplayVehicleDetails();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("No available vehicles.");
        }

        // SearchVehicle Overloading - int
        public void SearchVehicle(int vehicleId)
        {
            Vehicle vehicle = vehicles.Find(v => v.VehicleId == vehicleId);

            if (vehicle != null)
                vehicle.DisplayVehicleDetails();
            else
                Console.WriteLine("Vehicle not found.");
        }

        // SearchVehicle Overloading - string
        public void SearchVehicle(string vehicleName)
        {
            bool found = false;

            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.VehicleName.Equals(
                    vehicleName, StringComparison.OrdinalIgnoreCase))
                {
                    vehicle.DisplayVehicleDetails();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("Vehicle not found.");
        }

        // SearchVehicle Overloading - decimal
        public void SearchVehicle(decimal maximumRentalPrice)
        {
            bool found = false;

            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.RentalPricePerDay <= maximumRentalPrice)
                {
                    vehicle.DisplayVehicleDetails();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("No vehicles within this price.");
        }

        // Static Method Overloading - CalculateBill
        public static decimal CalculateBill(decimal price)
        {
            return price + Vehicle.CalculateGST(price);
        }

        public static decimal CalculateBill(decimal price, int days)
        {
            decimal amount = price * days;
            return amount + Vehicle.CalculateGST(amount);
        }

        public static decimal CalculateBill(
            decimal price, int days, decimal discount)
        {
            decimal amount = price * days;
            amount -= amount * discount / 100;

            return amount + Vehicle.CalculateGST(amount);
        }

        // Non-Static Method Overloading - DisplayBooking
        public void DisplayBooking(int bookingId, string customerName)
        {
            Console.WriteLine("Booking ID: " + bookingId);
            Console.WriteLine("Customer Name: " + customerName);
        }

        public void DisplayBooking(string customerName, int bookingId)
        {
            Console.WriteLine("Customer Name: " + customerName);
            Console.WriteLine("Booking ID: " + bookingId);
        }

        // Optional Parameters
        public Rental BookVehicle(
            int vehicleId,
            string customerName,
            int rentalDays = 1,
            bool insuranceRequired = false,
            decimal discountPercentage = 0)
        {
            Vehicle vehicle = vehicles.Find(v => v.VehicleId == vehicleId);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                return null;
            }

            if (!vehicle.IsAvailable)
            {
                Console.WriteLine("Vehicle is already rented.");
                return null;
            }

            if (!Vehicle.ValidateRentalDays(rentalDays))
            {
                Console.WriteLine("Invalid rental days. Maximum is 30 days.");
                return null;
            }

            if (discountPercentage < 0 || discountPercentage > 100)
            {
                Console.WriteLine("Invalid discount percentage.");
                return null;
            }

            Customer customer = customers.Find(c =>
                c.CustomerName.Equals(
                    customerName, StringComparison.OrdinalIgnoreCase));

            if (customer == null)
            {
                Console.WriteLine("Customer not registered. Register first.");
                return null;
            }

            // Base Rental Amount
            decimal baseAmount =
                vehicle.RentalPricePerDay * rentalDays;

            // Runtime Polymorphism
            decimal vehicleAmount = vehicle.CalculateRental(rentalDays);

            // Vehicle-Specific Fixed Charge
            decimal vehicleExtraCharge = vehicleAmount - baseAmount;

            // Optional Insurance Charge
            decimal insuranceCharge = insuranceRequired ? 500m : 0m;

            decimal additionalCharges =
                vehicleExtraCharge + insuranceCharge;

            Rental rental = new Rental(
                ++nextBookingId,
                vehicle,
                customer,
                rentalDays,
                additionalCharges,
                discountPercentage
            );

            // Update vehicle availability
            vehicle.RentVehicle();

            bookings.Add(rental);

            // Update Static Fields
            Vehicle.totalBookings++;
            Vehicle.totalRevenue += rental.FinalAmount;

            // Display Booking Information
            rental.DisplayInvoice();

            Console.WriteLine("\nVehicle Booked Successfully!");
            Console.WriteLine("Booking ID: " + rental.BookingId);
            Console.WriteLine("Vehicle: " + vehicle.VehicleName);
            Console.WriteLine("Customer: " + customer.CustomerName);

            return rental;
        }

        // Return Vehicle
        public void ReturnVehicle(int bookingId)
        {
            Rental rental = bookings.Find(b =>
                b.BookingId == bookingId && !b.IsReturned);

            if (rental == null)
            {
                Console.WriteLine("Active booking not found.");
                return;
            }

            rental.RentedVehicle.ReturnVehicle();
            rental.IsReturned = true;

            Console.WriteLine("Vehicle Returned Successfully!");
            Console.WriteLine("Vehicle: " + rental.RentedVehicle.VehicleName);
        }

        // Booking History
        public void DisplayBookingHistory()
        {
            if (bookings.Count == 0)
            {
                Console.WriteLine("No booking history available.");
                return;
            }

            Console.WriteLine("\n========== BOOKING HISTORY ==========");

            foreach (Rental rental in bookings)
            {
                Console.WriteLine("\nBooking ID    : " + rental.BookingId);
                Console.WriteLine("Customer      : " +
                    rental.RentedCustomer.CustomerName);
                Console.WriteLine("Vehicle       : " +
                    rental.RentedVehicle.VehicleName);
                Console.WriteLine("Rental Days   : " + rental.RentalDays);
                Console.WriteLine("Final Amount  : Rs. " + rental.FinalAmount);
                Console.WriteLine("Status        : " +
                    (rental.IsReturned ? "Returned" : "Active"));
            }
        }

        // Demonstrate params
        public void DemonstrateAdditionalCharges()
        {
            Console.WriteLine("\n========== PARAMS DEMONSTRATION ==========");

            Console.WriteLine("Zero Arguments: Rs. " +
                Vehicle.CalculateTotalAdditionalCharges());

            Console.WriteLine("Two Arguments: Rs. " +
                Vehicle.CalculateTotalAdditionalCharges(100m, 200m));

            Console.WriteLine("Three Arguments: Rs. " +
                Vehicle.CalculateTotalAdditionalCharges(100m, 500m, 200m));

            Console.WriteLine("Five Arguments: Rs. " +
                Vehicle.CalculateTotalAdditionalCharges(
                    100m, 500m, 200m, 300m, 400m));
        }

        // Demonstrate Static and Non-Static Overloading
        public void DemonstrateOverloading()
        {
            Console.WriteLine("\n========== METHOD OVERLOADING ==========");

            Console.WriteLine("Bill 1: Rs. " +
                CalculateBill(1000m));

            Console.WriteLine("Bill 2: Rs. " +
                CalculateBill(1000m, 5));

            Console.WriteLine("Bill 3: Rs. " +
                CalculateBill(1000m, 5, 10m));

            DisplayBooking(1001, "Ravi Kumar");
            DisplayBooking("Akbar Shaik", 1002);
        }

        // Demonstrate Named Arguments
        public void DemonstrateNamedArguments()
        {
            Customer.RegisterCustomer(
                customerName: "Ravi Kumar",
                email: "ravi@gmail.com",
                phoneNumber: "9876543210",
                age: 25,
                city: "Hyderabad"
            );

            Customer.RegisterCustomer(
                city: "Vijayawada",
                age: 24,
                phoneNumber: "9123456780",
                email: "kiran@gmail.com",
                customerName: "Kiran Kumar"
            );
        }

        // Demonstrate Optional Parameters
        public void DemonstrateOptionalParameters()
        {
            Console.WriteLine("\n========== OPTIONAL PARAMETERS ==========");
            Console.WriteLine("BookVehicle(vehicleId, customerName)");
            Console.WriteLine("BookVehicle(vehicleId, customerName, rentalDays, insuranceRequired, discountPercentage)");
            Console.WriteLine("Named arguments can skip optional parameters.");
        }
    }

    // Separate Class with Private Constructor
    public class RentalConfiguration
    {
        public string CompanyName { get; private set; }
        public decimal GST { get; private set; }

        private RentalConfiguration()
        {
            CompanyName = "Akbar Vehicle Rentals";
            GST = 18m;
        }

        public static RentalConfiguration CreateConfiguration()
        {
            return new RentalConfiguration();
        }

        public void DisplayConfiguration()
        {
            Console.WriteLine("\nCompany: " + CompanyName);
            Console.WriteLine("GST: " + GST + "%");
        }
    }
}
