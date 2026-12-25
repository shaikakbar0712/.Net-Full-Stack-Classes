using System;
using System.IO;
using Microsoft.CSharp.RuntimeBinder;

using CourierManagement.Models;
using CourierManagement.Interfaces;
using CourierManagement.Services;
using CourierManagement.Exceptions;
using CourierManagement.Utilities;

namespace CourierManagementSystem
{
    internal class Program
    {
        static ShipmentService shipmentService = new ShipmentService();

        static DeliveryService deliveryService = new DeliveryService();

        static int nextShipmentId = 1001;

        static int nextCustomerId = 2;

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("     COURIER AND LOGISTICS SYSTEM");
            Console.WriteLine("========================================");

            SeedCustomers();

            bool running = true;

            while (running)
            {
                ShowMenu();

                int choice = InputHelper.ReadInt("Enter your choice: ");

                try
                {
                    switch (choice)
                    {
                        case 1:
                            RegisterCustomer();
                            break;

                        case 2:
                            BookDomesticShipment();
                            break;

                        case 3:
                            BookInternationalShipment();
                            break;

                        case 4:
                            BookExpressShipment();
                            break;

                        case 5:
                            shipmentService.DisplayAllShipments();
                            break;

                        case 6:
                            TrackShipment();
                            break;

                        case 7:
                            CalculateDeliveryCharges();
                            break;

                        case 8:
                            CalculatePackageDimensions();
                            break;

                        case 9:
                            UpdateShipmentStatus();
                            break;

                        case 10:
                            CancelShipment();
                            break;

                        case 11:
                            DisplayShipmentStatistics();
                            break;

                        case 12:
                            running = false;

                            Console.WriteLine(
                                "Thank you for using Courier Management System."
                            );
                            break;

                        default:
                            Console.WriteLine(
                                "Invalid choice. Select between 1 and 12."
                            );
                            break;
                    }
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine(
                        "InvalidWeightException: " + ex.Message
                    );
                }
                catch (ShipmentNotFoundException ex)
                {
                    Console.WriteLine(
                        "ShipmentNotFoundException: " + ex.Message
                    );
                }
                catch (InvalidDestinationException ex)
                {
                    Console.WriteLine(
                        "InvalidDestinationException: " + ex.Message
                    );
                }
                catch (DeliveryLimitExceededException ex)
                {
                    Console.WriteLine(
                        "DeliveryLimitExceededException: " + ex.Message
                    );
                }
                catch (Exception ex) when (
                    ex is ArgumentException || ex is FormatException)
                {
                    Console.WriteLine("Input Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error handled: " + ex.Message);
                }
                finally
                {
                    Console.WriteLine(
                        "\n----------------------------------------"
                    );
                }
            }
        }

        // Main Menu
        static void ShowMenu()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("     COURIER AND LOGISTICS SYSTEM");
            Console.WriteLine("========================================");

            Console.WriteLine("1. Register Customer");
            Console.WriteLine("2. Book Domestic Shipment");
            Console.WriteLine("3. Book International Shipment");
            Console.WriteLine("4. Book Express Shipment");
            Console.WriteLine("5. Display All Shipments");
            Console.WriteLine("6. Track Shipment");
            Console.WriteLine("7. Calculate Delivery Charges");
            Console.WriteLine("8. Calculate Package Dimensions");
            Console.WriteLine("9. Update Delivery Status");
            Console.WriteLine("10. Cancel Shipment");
            Console.WriteLine("11. Display Shipment Statistics");
            Console.WriteLine("12. Exit");
        }

        // Sample Customer and Record Demonstration
        static void SeedCustomers()
        {
            Customer customer1 = new Customer(
                1,
                "Ravi Kumar",
                "ravi@gmail.com",
                "9876543210",
                "Vijayawada"
            );

            Customer customer2 = new Customer(
                1,
                "Ravi Kumar",
                "ravi@gmail.com",
                "9876543210",
                "Vijayawada"
            );

            shipmentService.RegisterCustomer(customer1);

            Console.WriteLine("\n========== RECORD DEMONSTRATION ==========");

            Console.WriteLine(
                "Customer 1: " + customer1.CustomerName +
                ", " + customer1.Address
            );

            Console.WriteLine(
                "Customer 2: " + customer2.CustomerName +
                ", " + customer2.Address
            );

            Console.WriteLine(
                "\nRecord Equality: " + (customer1 == customer2)
            );

            Customer updatedCustomer = customer1 with
            {
                Address = "Hyderabad"
            };

            Console.WriteLine(
                "\nOriginal Address: " + customer1.Address
            );

            Console.WriteLine(
                "Updated Address: " + updatedCustomer.Address
            );

            Console.WriteLine("\nRecord ToString():");
            Console.WriteLine(customer1);
        }

        // Register Customer
        static void RegisterCustomer()
        {
            Console.WriteLine("\n========== REGISTER CUSTOMER ==========");

            Customer customer = new Customer(
                nextCustomerId++,
                InputHelper.ReadText("Customer Name: "),
                InputHelper.ReadText("Email: "),
                InputHelper.ReadText("Phone Number: "),
                InputHelper.ReadText("Address: ")
            );

            shipmentService.RegisterCustomer(customer);

            Console.WriteLine(customer);
        }

        // Read Common Shipment Information
        static (
            string Sender,
            string Receiver,
            string Source,
            string Destination,
            double Weight,
            PackageDimensions Dimensions
        ) ReadCommonShipmentDetails()
        {
            string sender = InputHelper.ReadText("Sender Name: ");

            string receiver = InputHelper.ReadText("Receiver Name: ");

            string source = InputHelper.ReadText("Source: ");

            string destination = InputHelper.ReadText("Destination: ");

            if (source.Equals(
                destination,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDestinationException(
                    "Please provide a valid shipment destination."
                );
            }

            double weight = InputHelper.ReadWeight();

            Console.WriteLine("\nEnter Package Dimensions in cm");

            double length = InputHelper.ReadPositiveDouble("Length: ");

            double width = InputHelper.ReadPositiveDouble("Width: ");

            double height = InputHelper.ReadPositiveDouble("Height: ");

            PackageDimensions dimensions = new PackageDimensions(
                length,
                width,
                height
            );

            Console.WriteLine("\nPackage Measurement Details:");

            dimensions.DisplayDimensions();

            return (
                sender,
                receiver,
                source,
                destination,
                weight,
                dimensions
            );
        }

        // Book Domestic Shipment
        static void BookDomesticShipment()
        {
            Console.WriteLine("\n========== DOMESTIC SHIPMENT ==========");

            var data = ReadCommonShipmentDetails();

            double distance = InputHelper.ReadPositiveDouble(
                "Distance (km): "
            );

            string state = InputHelper.ReadText("State: ");

            DomesticShipment shipment = new DomesticShipment(
                GenerateShipmentId(),
                data.Sender,
                data.Receiver,
                data.Source,
                data.Destination,
                data.Weight,
                distance,
                state
            );

            CompleteBooking(shipment, 0, 0);
        }

        // Book Express Shipment
        static void BookExpressShipment()
        {
            Console.WriteLine("\n========== EXPRESS SHIPMENT ==========");

            var data = ReadCommonShipmentDetails();

            double distance = InputHelper.ReadPositiveDouble(
                "Distance (km): "
            );

            string state = InputHelper.ReadText("State: ");

            string priority = InputHelper.ReadText("Priority Level: ");

            int hours = InputHelper.ReadInt(
                "Expected Delivery Hours: "
            );

            if (hours <= 0)
            {
                throw new ArgumentException(
                    "Expected delivery hours must be greater than zero."
                );
            }

            ExpressShipment shipment = new ExpressShipment(
                GenerateShipmentId(),
                data.Sender,
                data.Receiver,
                data.Source,
                data.Destination,
                data.Weight,
                distance,
                state,
                priority,
                hours
            );

            CompleteBooking(shipment, 100, 0);
        }

        // Book International Shipment
        static void BookInternationalShipment()
        {
            Console.WriteLine(
                "\n========== INTERNATIONAL SHIPMENT =========="
            );

            var data = ReadCommonShipmentDetails();

            string country = InputHelper.ReadText(
                "Destination Country: "
            );

            decimal customsCharge = InputHelper.ReadDecimal(
                "Customs Charge: "
            );

            if (customsCharge < 0)
            {
                throw new ArgumentException(
                    "Customs charge cannot be negative."
                );
            }

            decimal shippingCharge = (decimal)data.Weight * 500;

            InternationalShipment shipment =
                new InternationalShipment(
                    GenerateShipmentId(),
                    data.Sender,
                    data.Receiver,
                    data.Source,
                    data.Destination,
                    data.Weight,
                    country,
                    customsCharge,
                    shippingCharge
                );

            IInsurable insurable = shipment;

            decimal insurance = insurable.CalculateInsurance();

            insurable.DisplayInsuranceDetails();

            CompleteBooking(
                shipment,
                insurance,
                customsCharge
            );
        }

        // Generate Unique Shipment ID
        static string GenerateShipmentId()
        {
            return "SH" + nextShipmentId++;
        }

        // Complete Booking and Generate Invoice
        static void CompleteBooking(
            Shipment shipment,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            shipmentService.AddShipment(shipment);

            decimal totalDeliveryCharge =
                shipment.CalculateDeliveryCharge();

            decimal expressCharge = 0;

            decimal baseDeliveryCharge = totalDeliveryCharge;

            if (shipment is ExpressShipment)
            {
                expressCharge = 200;

                baseDeliveryCharge -= expressCharge;
            }

            if (shipment is InternationalShipment)
            {
                baseDeliveryCharge -= customsCharge;
            }

            decimal deliveryChargeForBill =
                baseDeliveryCharge + expressCharge;

            var bill = shipmentService.CalculateShipmentBill(
                deliveryChargeForBill,
                insuranceCharge,
                customsCharge
            );

            Console.WriteLine("\n========================================");
            Console.WriteLine("       SHIPMENT BOOKING DETAILS");
            Console.WriteLine("========================================");

            shipment.DisplayShipmentDetails();

            Console.WriteLine("\n========================================");
            Console.WriteLine("          SHIPMENT INVOICE");
            Console.WriteLine("========================================");

            Console.WriteLine(
                "Base Delivery Charge : Rs. " + baseDeliveryCharge
            );

            if (expressCharge > 0)
            {
                Console.WriteLine(
                    "Express Charge       : Rs. " + expressCharge
                );
            }

            Console.WriteLine(
                "Insurance Charge     : Rs. " + insuranceCharge
            );

            if (customsCharge > 0)
            {
                Console.WriteLine(
                    "Customs Charge       : Rs. " + customsCharge
                );
            }

            Console.WriteLine(
                "Subtotal             : Rs. " + bill.Subtotal
            );

            Console.WriteLine(
                "GST (18%)            : Rs. " + bill.GSTAmount
            );

            Console.WriteLine("----------------------------------------");

            Console.WriteLine(
                "Final Amount         : Rs. " + bill.FinalAmount
            );

            Console.WriteLine("----------------------------------------");

            Console.WriteLine("\nShipment Booked Successfully!");
        }

        // Track Shipment
        static void TrackShipment()
        {
            string id = InputHelper.ReadText(
                "Enter Shipment ID: "
            );

            shipmentService.Track(id);

            Shipment shipment = shipmentService.FindShipment(id);

            if (shipment is ITrackable trackable)
            {
                deliveryService.TrackDelivery(trackable);
            }
        }

        // Calculate Delivery Charges
        static void CalculateDeliveryCharges()
        {
            Console.WriteLine("\n========== METHOD OVERLOADING ==========");

            shipmentService.DemonstrateOverloading();

            Console.WriteLine("\n========== SHIPMENT CHARGE ==========");

            string id = InputHelper.ReadText(
                "Enter Shipment ID: "
            );

            Shipment shipment = shipmentService.FindShipment(id);

            Console.WriteLine(
                "Delivery Charge: Rs. " +
                shipment.CalculateDeliveryCharge()
            );

            // Late Binding Demonstration
            Console.WriteLine("\n========== LATE BINDING ==========");

            Shipment domestic = new DomesticShipment(
                "DEMO1001",
                "Ravi",
                "Sai",
                "Vijayawada",
                "Hyderabad",
                10,
                300,
                "Telangana"
            );

            Shipment international = new InternationalShipment(
                "DEMO1002",
                "Ravi",
                "Sai",
                "India",
                "London",
                10,
                "United Kingdom",
                300,
                5000
            );

            Shipment express = new ExpressShipment(
                "DEMO1003",
                "Ravi",
                "Sai",
                "Vijayawada",
                "Hyderabad",
                10,
                300,
                "Telangana",
                "High",
                12
            );

            Console.WriteLine(
                "Domestic Charge      : Rs. " +
                domestic.CalculateDeliveryCharge()
            );

            Console.WriteLine(
                "International Charge : Rs. " +
                international.CalculateDeliveryCharge()
            );

            Console.WriteLine(
                "Express Charge       : Rs. " +
                express.CalculateDeliveryCharge()
            );
        }

        // Struct and Value Type Demonstration
        static void CalculatePackageDimensions()
        {
            Console.WriteLine("\n========== PACKAGE DIMENSIONS ==========");

            PackageDimensions dimensions =
                new PackageDimensions(50, 40, 30);

            PackageDimensions copiedDimensions = dimensions;

            copiedDimensions.Length = 20;

            Console.WriteLine("\nOriginal Struct:");

            dimensions.DisplayDimensions();

            Console.WriteLine("\nCopied Struct:");

            copiedDimensions.DisplayDimensions();

            IMeasurable measurable = dimensions;

            Console.WriteLine(
                "\nInterface Volume: " +
                measurable.CalculateVolume()
            );

            Console.WriteLine("\n========== DYNAMIC TYPE ==========");

            DemonstrateDynamicType();

            Console.WriteLine("\n========== EXCEPTION TESTS ==========");

            DemonstrateBuiltInExceptions();
        }

        // Dynamic Type Demonstration
        static void DemonstrateDynamicType()
        {
            dynamic trackingId = 1001;

            shipmentService.DisplayTrackingInformation(trackingId);

            trackingId = "SH1001";

            shipmentService.DisplayTrackingInformation(trackingId);

            trackingId = new TrackingDetails(
                "SH1001",
                "Vijayawada",
                "Booked",
                DateTime.Now
            );

            shipmentService.DisplayTrackingInformation(trackingId);

            trackingId = true;

            shipmentService.DisplayTrackingInformation(trackingId);

            // var and dynamic difference
            var normalVariable = "This is a string";

            dynamic dynamicVariable = 100;

            dynamicVariable = "Now this is a string";

            Console.WriteLine("\nVar Value: " + normalVariable);

            Console.WriteLine("Dynamic Value: " + dynamicVariable);

            Console.WriteLine(
                "Dynamic Runtime Type: " +
                dynamicVariable.GetType().Name
            );

            // Runtime Binding Error
            try
            {
                dynamic invalidValue = 10;

                Console.WriteLine(invalidValue.UnknownMember);
            }
            catch (RuntimeBinderException)
            {
                Console.WriteLine(
                    "Runtime Binding Error handled: Invalid member access."
                );
            }
        }

        // Built-in Exception Demonstrations
        static void DemonstrateBuiltInExceptions()
        {
            // FormatException
            try
            {
                int value = int.Parse("ABC");

                Console.WriteLine(value);
            }
            catch (FormatException)
            {
                Console.WriteLine(
                    "FormatException: Invalid number format."
                );
            }

            // OverflowException
            try
            {
                int value = int.Parse("999999999999999999999");

                Console.WriteLine(value);
            }
            catch (OverflowException)
            {
                Console.WriteLine(
                    "OverflowException: Number is too large."
                );
            }

            // DivideByZeroException
            try
            {
                int deliveryCharge = 100;

                int divisor = 0;

                int result = deliveryCharge / divisor;

                Console.WriteLine(result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine(
                    "Error: Division by zero is not allowed."
                );
            }
            finally
            {
                Console.WriteLine("Division test completed.");
            }

            // NullReferenceException
            try
            {
                Shipment shipment = null;

                Console.WriteLine(shipment.ShipmentId);
            }
            catch (NullReferenceException)
            {
                Console.WriteLine(
                    "Error: Shipment reference is not initialized."
                );
            }

            // IndexOutOfRangeException
            try
            {
                Shipment[] shipmentArray = new Shipment[1];

                Console.WriteLine(shipmentArray[2].ShipmentId);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine(
                    "Error: Invalid shipment array index."
                );
            }

            // FileNotFoundException
            try
            {
                using (StreamReader reader =
                    new StreamReader("missing-shipment-report.txt"))
                {
                    Console.WriteLine(reader.ReadToEnd());
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine(
                    "Error: Shipment report file not found."
                );
            }

            // ArgumentException and Exception Filter
            try
            {
                throw new ArgumentException(
                    "Invalid shipment arguments."
                );
            }
            catch (Exception ex) when (
                ex is ArgumentException)
            {
                Console.WriteLine(
                    "Exception Filter: " + ex.Message
                );
            }
        }

        // Update Delivery Status
        static void UpdateShipmentStatus()
        {
            string id = InputHelper.ReadText(
                "Enter Shipment ID: "
            );

            Console.WriteLine("\n1. In Transit");

            Console.WriteLine("2. Out for Delivery");

            Console.WriteLine("3. Delivered");

            int choice = InputHelper.ReadInt(
                "Select Status: "
            );

            string status;

            switch (choice)
            {
                case 1:
                    status = "In Transit";
                    break;

                case 2:
                    status = "Out for Delivery";
                    break;

                case 3:
                    status = "Delivered";
                    break;

                default:
                    throw new ArgumentException(
                        "Invalid delivery status."
                    );
            }

            Shipment shipment = shipmentService.FindShipment(id);

            shipmentService.UpdateStatus(id, status);

            if (shipment is IDeliverable deliverable &&
                status == "Delivered")
            {
                deliveryService.CompleteDelivery(deliverable);
            }

            Console.WriteLine(
                "Shipment status updated successfully."
            );
        }

        // Cancel Shipment
        static void CancelShipment()
        {
            string id = InputHelper.ReadText(
                "Enter Shipment ID: "
            );

            shipmentService.UpdateStatus(id, "Cancelled");

            Console.WriteLine(
                "Shipment cancelled successfully."
            );
        }

        // Shipment Statistics
        static void DisplayShipmentStatistics()
        {
            Console.WriteLine(
                "\n========== SHIPMENT STATISTICS =========="
            );

            var statistics =
                shipmentService.GetShipmentStatistics();

            // Named Tuple Access
            Console.WriteLine(
                "Total Shipments     : " +
                statistics.TotalShipments
            );

            Console.WriteLine(
                "Delivered Shipments : " +
                statistics.DeliveredShipments
            );

            Console.WriteLine(
                "Pending Shipments   : " +
                statistics.PendingShipments
            );

            Console.WriteLine(
                "Cancelled Shipments : " +
                statistics.CancelledShipments
            );

            // Tuple Deconstruction
            var (
                total,
                delivered,
                pending,
                cancelled
            ) = statistics;

            Console.WriteLine("\nTuple Deconstruction:");

            Console.WriteLine(
                $"{total}, {delivered}, {pending}, {cancelled}"
            );
        }
    }
}