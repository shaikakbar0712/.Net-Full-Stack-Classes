
using System;

namespace VehicleRentalSystem
{
    public class Program
    {
        static RentalService service = new RentalService();

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("     VEHICLE RENTAL MANAGEMENT SYSTEM");
            Console.WriteLine("========================================");

            CreateSampleVehicles();

            DemonstrateConstructors();
            DemonstrateTypeCasting();

            RentalConfiguration configuration =
                RentalConfiguration.CreateConfiguration();

            configuration.DisplayConfiguration();

            service.DemonstrateAdditionalCharges();
            service.DemonstrateOverloading();
            service.DemonstrateNamedArguments();
            service.DemonstrateOptionalParameters();

            // Main Menu
            int choice = 0;

            do
            {
                DisplayMenu();

                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number.");
                    choice = 0;
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddVehicle();
                        break;

                    case 2:
                        service.DisplayAllVehicles();
                        break;

                    case 3:
                        service.DisplayAvailableVehicles();
                        break;

                    case 4:
                        RegisterCustomer();
                        break;

                    case 5:
                        SearchVehicle();
                        break;

                    case 6:
                        BookVehicle();
                        break;

                    case 7:
                        ReturnVehicle();
                        break;

                    case 8:
                        CalculateRentalBill();
                        break;

                    case 9:
                        service.DisplayBookingHistory();
                        break;

                    case 10:
                        Vehicle.DisplayCompanyDetails();
                        Vehicle.DisplayStatistics();
                        break;

                    case 11:
                        Console.WriteLine("Thank you for using our service!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }

            } while (choice != 11);
        }

        // Display Menu
        static void DisplayMenu()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       VEHICLE RENTAL MANAGEMENT");
            Console.WriteLine("========================================");

            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Display All Vehicles");
            Console.WriteLine("3. Display Available Vehicles");
            Console.WriteLine("4. Register Customer");
            Console.WriteLine("5. Search Vehicle");
            Console.WriteLine("6. Book Vehicle");
            Console.WriteLine("7. Return Vehicle");
            Console.WriteLine("8. Calculate Rental Bill");
            Console.WriteLine("9. Display Booking History");
            Console.WriteLine("10. Display Company Statistics");
            Console.WriteLine("11. Exit");

            Console.WriteLine("========================================");
        }

        // Create Two Objects for Each Vehicle Type
        static void CreateSampleVehicles()
        {
            Console.WriteLine("\nCreating Sample Vehicles...");

            // Cars
            Car car1 = new Car(
                101, "Hyundai Creta", 1500m,
                "AP39AB1234", 5, "Petrol", true);

            Car car2 = new Car(
                102, "Maruti Swift", 1200m,
                "AP39CD5678", 5, "Petrol", false);

            // Bikes
            Bike bike1 = new Bike(
                201, "Royal Enfield", 500m,
                "AP39EF1234", 350, true, 35m);

            Bike bike2 = new Bike(
                202, "Yamaha R15", 700m,
                "AP39GH5678", 155, true, 40m);

            // Trucks
            Truck truck1 = new Truck(
                301, "Tata Lorry", 3000m,
                "AP39IJ1234", 10m, 6, 15m);

            Truck truck2 = new Truck(
                302, "Ashok Leyland", 3500m,
                "AP39KL5678", 15m, 10, 20m);

            service.AddVehicle(car1);
            service.AddVehicle(car2);
            service.AddVehicle(bike1);
            service.AddVehicle(bike2);
            service.AddVehicle(truck1);
            service.AddVehicle(truck2);

            // Sample Customer
            Customer sampleCustomer = new Customer(
                "Ravi Kumar",
                "ravi@gmail.com",
                "9876543210",
                25,
                "Hyderabad"
            );

            service.AddCustomer(sampleCustomer);

            Console.WriteLine("\nSix Sample Vehicles Created Successfully!");
            Console.WriteLine("Sample Customer: Ravi Kumar");
        }

        // Constructor Demonstration
        static void DemonstrateConstructors()
        {
            Console.WriteLine("\n========== CONSTRUCTOR DEMONSTRATION ==========");

            // Parameterless Constructor
            Vehicle defaultVehicle = new Vehicle();

            // Two Parameter Constructor
            Vehicle twoParameterVehicle =
                new Vehicle(901, "Test Vehicle");

            // Three Parameter Constructor
            Vehicle parameterizedVehicle =
                new Vehicle(902, "Test Car", 1500m);

            // Copy Constructor
            Vehicle copiedVehicle = new Vehicle(twoParameterVehicle);

            Console.WriteLine("\nCopied Vehicle Details:");
            copiedVehicle.DisplayVehicleDetails();

            // Demonstrate this keyword for current object method
            copiedVehicle.DisplayCurrentVehicleDetails();

            Console.WriteLine("\nTotal Vehicles: " + Vehicle.totalVehicles);
        }

        // Type Casting Demonstration
        static void DemonstrateTypeCasting()
        {
            Console.WriteLine("\n========== TYPE CASTING ==========");

            // 1. Implicit Type Casting
            Console.WriteLine("\n--- Implicit Casting ---");

            byte byteValue = 10;
            int intValue = byteValue;

            Console.WriteLine("Byte: " + byteValue);
            Console.WriteLine("Byte to Int: " + intValue);

            int number = 100;
            long longValue = number;

            Console.WriteLine("Int: " + number);
            Console.WriteLine("Int to Long: " + longValue);

            int number2 = 50;
            double doubleValue = number2;

            Console.WriteLine("Int: " + number2);
            Console.WriteLine("Int to Double: " + doubleValue);

            char character = 'A';
            int characterValue = character;

            Console.WriteLine("Char: " + character);
            Console.WriteLine("Char to Int: " + characterValue);

            // 2. Explicit Type Casting
            Console.WriteLine("\n--- Explicit Casting ---");

            double decimalNumber = 100.75;
            int convertedInt = (int)decimalNumber;

            Console.WriteLine("Double: " + decimalNumber);
            Console.WriteLine("Double to Int: " + convertedInt);

            decimal decimalValue = 250.85m;
            int convertedDecimal = (int)decimalValue;

            Console.WriteLine("Decimal: " + decimalValue);
            Console.WriteLine("Decimal to Int: " + convertedDecimal);

            long largeNumber = 5000;
            int convertedLong = (int)largeNumber;

            Console.WriteLine("Long: " + largeNumber);
            Console.WriteLine("Long to Int: " + convertedLong);

            int asciiValue = 65;
            char convertedChar = (char)asciiValue;

            Console.WriteLine("Int: " + asciiValue);
            Console.WriteLine("Int to Char: " + convertedChar);

            // 3. Upcasting
            Console.WriteLine("\n--- Upcasting and Runtime Polymorphism ---");

            Vehicle vehicle1 = new Car(
                501, "Test Car", 1500m,
                "TEST-CAR", 5, "Petrol", true);

            Vehicle vehicle2 = new Bike(
                502, "Test Bike", 500m,
                "TEST-BIKE", 150, true, 40m);

            Vehicle vehicle3 = new Truck(
                503, "Test Truck", 3000m,
                "TEST-TRUCK", 10m, 6, 15m);

            Console.WriteLine("Car Rental: Rs. " +
                vehicle1.CalculateRental(2));

            Console.WriteLine("Bike Rental: Rs. " +
                vehicle2.CalculateRental(2));

            Console.WriteLine("Truck Rental: Rs. " +
                vehicle3.CalculateRental(2));

            // 4. Downcasting
            Console.WriteLine("\n--- Downcasting ---");

            if (vehicle1 is Car car)
            {
                Console.WriteLine("Car Seats: " + car.NumberOfSeats);
                Console.WriteLine("Car Fuel: " + car.FuelType);
            }

            if (vehicle2 is Bike bike)
            {
                Console.WriteLine("Bike CC: " + bike.EngineCapacity);
                Console.WriteLine("Bike Mileage: " + bike.Mileage);
            }

            if (vehicle3 is Truck truck)
            {
                Console.WriteLine("Truck Wheels: " + truck.NumberOfWheels);
                Console.WriteLine("Truck Capacity: " + truck.MaximumLoad);
            }

            // Safe Invalid Conversion
            if (vehicle1 is Bike invalidBike)
            {
                Console.WriteLine("Bike found: " + invalidBike.VehicleName);
            }
            else
            {
                Console.WriteLine("Car cannot be converted into Bike.");
            }
        }

        // Add Vehicle
        static void AddVehicle()
        {
            Console.WriteLine("\n1. Car");
            Console.WriteLine("2. Bike");
            Console.WriteLine("3. Truck");

            int type = ReadInt("Select Vehicle Type: ");

            string name = ReadString("Enter Vehicle Name: ");
            string registration = ReadString("Enter Registration Number: ");
            string color = ReadString("Enter Vehicle Color: ");

            decimal price = ReadDecimal("Enter Rental Price Per Day: ");

            if (price <= 0)
            {
                Console.WriteLine("Rental price must be greater than zero.");
                return;
            }

            int id = Vehicle.GenerateVehicleId();

            Vehicle vehicle = null;

            switch (type)
            {
                case 1:
                    int seats = ReadInt("Enter Number of Seats: ");
                    string fuel = ReadString("Enter Fuel Type: ");
                    bool ac = ReadYesNo("Is AC Available? (yes/no): ");

                    vehicle = new Car(
                        id, name, price, registration,
                        seats, fuel, ac);
                    break;

                case 2:
                    int cc = ReadInt("Enter Engine Capacity: ");
                    bool helmet = ReadYesNo("Is Helmet Available? (yes/no): ");
                    decimal mileage = ReadDecimal("Enter Mileage: ");

                    vehicle = new Bike(
                        id, name, price, registration,
                        cc, helmet, mileage);
                    break;

                case 3:
                    decimal capacity = ReadDecimal("Enter Loading Capacity: ");
                    int wheels = ReadInt("Enter Number of Wheels: ");
                    decimal maximumLoad = ReadDecimal("Enter Maximum Load: ");

                    vehicle = new Truck(
                        id, name, price, registration,
                        capacity, wheels, maximumLoad);
                    break;

                default:
                    Console.WriteLine("Invalid vehicle type.");
                    return;
            }

            vehicle.VehicleColor = color;

            service.AddVehicle(vehicle);

            Console.WriteLine("Generated Vehicle ID: " + vehicle.VehicleId);
        }

        // Register Customer
        static void RegisterCustomer()
        {
            Console.WriteLine("\n========== CUSTOMER REGISTRATION ==========");

            string name = ReadString("Enter Customer Name: ");
            string email = ReadString("Enter Email: ");
            string phone = ReadString("Enter Phone Number: ");
            int age = ReadInt("Enter Age: ");
            string city = ReadString("Enter City: ");

            Customer customer = Customer.RegisterCustomer(
                customerName: name,
                email: email,
                phoneNumber: phone,
                age: age,
                city: city
            );

            string pin = ReadString("Enter Four Digit PIN: ");

            customer.CustomerPin = pin;

            service.AddCustomer(customer);
        }

        // Search Vehicle
        static void SearchVehicle()
        {
            Console.WriteLine("\n1. Search By ID");
            Console.WriteLine("2. Search By Name");
            Console.WriteLine("3. Search By Maximum Price");

            int choice = ReadInt("Enter Choice: ");

            switch (choice)
            {
                case 1:
                    int id = ReadInt("Enter Vehicle ID: ");
                    service.SearchVehicle(id);
                    break;

                case 2:
                    string name = ReadString("Enter Vehicle Name: ");
                    service.SearchVehicle(name);
                    break;

                case 3:
                    decimal price = ReadDecimal("Enter Maximum Price: ");
                    service.SearchVehicle(price);
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        // Book Vehicle
        static void BookVehicle()
        {
            Console.WriteLine("\n========== VEHICLE BOOKING ==========");

            int id = ReadInt("Enter Vehicle ID: ");
            string customerName =
                ReadString("Enter Registered Customer Name: ");

            Console.WriteLine("\n1. Use Default Optional Values");
            Console.WriteLine("2. Enter All Optional Values");
            Console.WriteLine("3. Set Discount Only");

            int choice = ReadInt("Enter Choice: ");

            if (choice == 1)
            {
                // Only Required Parameters
                service.BookVehicle(
                    vehicleId: id,
                    customerName: customerName
                );
            }
            else if (choice == 2)
            {
                int days = ReadInt("Enter Rental Days: ");
                bool insurance =
                    ReadYesNo("Insurance Required? (yes/no): ");
                decimal discount =
                    ReadDecimal("Enter Discount Percentage: ");

                // All Parameters
                service.BookVehicle(
                    vehicleId: id,
                    customerName: customerName,
                    rentalDays: days,
                    insuranceRequired: insurance,
                    discountPercentage: discount
                );
            }
            else if (choice == 3)
            {
                decimal discount =
                    ReadDecimal("Enter Discount Percentage: ");

                // Skip other optional parameters using named arguments
                service.BookVehicle(
                    vehicleId: id,
                    customerName: customerName,
                    discountPercentage: discount
                );
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }

        // Return Vehicle
        static void ReturnVehicle()
        {
            int bookingId = ReadInt("Enter Booking ID: ");
            service.ReturnVehicle(bookingId);
        }

        // Calculate Rental Bill Using out Parameters
        static void CalculateRentalBill()
        {
            Console.WriteLine("\n========== RENTAL BILL CALCULATION ==========");

            decimal price = ReadDecimal("Enter Rental Price Per Day: ");
            int days = ReadInt("Enter Rental Days: ");

            if (price <= 0 || !Vehicle.ValidateRentalDays(days))
            {
                Console.WriteLine("Invalid price or rental duration.");
                return;
            }

            Vehicle.CalculateRentalBill(
                price,
                days,
                out decimal baseAmount,
                out decimal gstAmount,
                out decimal finalAmount
            );

            Console.WriteLine("\nBase Rental Amount : Rs. " + baseAmount);
            Console.WriteLine("GST Amount         : Rs. " + gstAmount);
            Console.WriteLine("Final Amount       : Rs. " + finalAmount);

            // in Parameter Demonstration
            Vehicle sample = service.vehicles[0];
            sample.DisplayRentalPrice(in price);
        }

        // Read Integer Input
        static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Please enter a valid integer.");
            }
        }

        // Read Decimal Input
        static decimal ReadDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Please enter a valid amount.");
            }
        }

        // Read String Input
        static string ReadString(string message)
        {
            string value;

            do
            {
                Console.Write(message);
                value = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("This field cannot be empty.");

            } while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        // Read Yes or No
        static bool ReadYesNo(string message)
        {
            while (true)
            {
                Console.Write(message);

                string answer = Console.ReadLine() ?? "";

                if (answer.Equals(
                    "yes", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (answer.Equals(
                    "no", StringComparison.OrdinalIgnoreCase))
                    return false;

                Console.WriteLine("Enter yes or no.");
            }
        }
    }
}
