using System;
using CourierManagement.Models;
using CourierManagement.Exceptions;
using CourierManagement.Interfaces;

namespace CourierManagement.Services
{
    public class ShipmentService
    {
        private Customer[] customers = new Customer[100];

        private Shipment[] shipments = new Shipment[100];

        private TrackingDetails[] trackingDetails = new TrackingDetails[100];

        private int customerCount = 0;

        private int shipmentCount = 0;

        private int trackingCount = 0;

        // Register Customer
        public void RegisterCustomer(Customer customer)
        {
            if (customerCount >= customers.Length)
            {
                throw new InvalidOperationException(
                    "Customer storage is full."
                );
            }

            customers[customerCount++] = customer;

            Console.WriteLine("Customer registered successfully.");
        }

        // Add Shipment
        public void AddShipment(Shipment shipment)
        {
            int todayBookings = 0;

            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].BookingDate.Date == DateTime.Today)
                {
                    todayBookings++;
                }
            }

            if (todayBookings >= 20)
            {
                throw new DeliveryLimitExceededException(
                    "Daily shipment booking limit exceeded."
                );
            }

            if (shipmentCount >= shipments.Length)
            {
                throw new InvalidOperationException(
                    "Shipment storage is full."
                );
            }

            shipments[shipmentCount++] = shipment;

            AddTrackingDetails(
                shipment.ShipmentId,
                shipment.Source,
                shipment.DeliveryStatus
            );
        }

        // Add Tracking Record
        private void AddTrackingDetails(
            string id,
            string location,
            string status)
        {
            if (trackingCount < trackingDetails.Length)
            {
                trackingDetails[trackingCount++] = new TrackingDetails(
                    id,
                    location,
                    status,
                    DateTime.Now
                );
            }
        }

        // Find Shipment
        public Shipment FindShipment(string id)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].ShipmentId.Equals(
                    id,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return shipments[i];
                }
            }

            throw new ShipmentNotFoundException(
                "Shipment not found. Please enter a valid shipment ID."
            );
        }

        // Display All Shipments
        public void DisplayAllShipments()
        {
            if (shipmentCount == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < shipmentCount; i++)
            {
                Console.WriteLine("\n----------------------------");

                shipments[i].DisplayShipmentDetails();
            }
        }

        // Track Shipment
        public void Track(string id)
        {
            Shipment shipment = FindShipment(id);

            Console.WriteLine("\nTracking Information");

            Console.WriteLine("Shipment ID : " + shipment.ShipmentId);
            Console.WriteLine("Source      : " + shipment.Source);
            Console.WriteLine("Destination : " + shipment.Destination);
            Console.WriteLine("Status      : " + shipment.DeliveryStatus);

            for (int i = 0; i < trackingCount; i++)
            {
                if (trackingDetails[i].TrackingId == id)
                {
                    Console.WriteLine(
                        "Last Updated: " + trackingDetails[i].UpdatedDate
                    );
                }
            }

            if (shipment is ITrackable trackable)
            {
                trackable.TrackShipment();
            }
        }

        // Update Shipment Status
        public void UpdateStatus(string id, string status)
        {
            Shipment shipment = FindShipment(id);

            shipment.UpdateDeliveryStatus(status);

            AddTrackingDetails(
                shipment.ShipmentId,
                shipment.Destination,
                status
            );
        }

        // Method Overloading - Early Binding
        public decimal CalculateCharge(double weight)
        {
            return (decimal)weight * 50;
        }

        public decimal CalculateCharge(double weight, double distance)
        {
            return (decimal)weight * 50 +
                   (decimal)distance * 2;
        }

        public decimal CalculateCharge(
            double weight,
            double distance,
            decimal insuranceCharge)
        {
            return (decimal)weight * 50 +
                   (decimal)distance * 2 +
                   insuranceCharge;
        }

        public void DemonstrateOverloading()
        {
            Console.WriteLine(
                "Charge using weight: Rs. " +
                CalculateCharge(10)
            );

            Console.WriteLine(
                "Charge using weight and distance: Rs. " +
                CalculateCharge(10, 50)
            );

            Console.WriteLine(
                "Charge using weight, distance and insurance: Rs. " +
                CalculateCharge(10, 50, 100)
            );
        }

        // Named Tuple - Shipment Bill
        public (
            decimal Subtotal,
            decimal GSTAmount,
            decimal FinalAmount
        ) CalculateShipmentBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            decimal subtotal =
                deliveryCharge +
                insuranceCharge +
                customsCharge;

            decimal gstAmount = subtotal * 0.18m;

            decimal finalAmount = subtotal + gstAmount;

            return (subtotal, gstAmount, finalAmount);
        }

        // Shipment Statistics
        public (
            int TotalShipments,
            int DeliveredShipments,
            int PendingShipments,
            int CancelledShipments
        ) GetShipmentStatistics()
        {
            int delivered = 0;

            int pending = 0;

            int cancelled = 0;

            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].DeliveryStatus == "Delivered")
                {
                    delivered++;
                }
                else if (shipments[i].DeliveryStatus == "Cancelled")
                {
                    cancelled++;
                }
                else
                {
                    pending++;
                }
            }

            return (
                shipmentCount,
                delivered,
                pending,
                cancelled
            );
        }

        // Dynamic Tracking Information
        public void DisplayTrackingInformation(dynamic value)
        {
            Console.WriteLine("\nTracking Value: " + value);

            Console.WriteLine(
                "Runtime Type: " + value.GetType().Name
            );

            if (value is TrackingDetails details)
            {
                Console.WriteLine("Tracking ID: " + details.TrackingId);
                Console.WriteLine("Location: " + details.CurrentLocation);
                Console.WriteLine("Status: " + details.DeliveryStatus);
            }
        }

        // Access Array Index for Exception Demonstration
        public Shipment GetShipmentByIndex(int index)
        {
            return shipments[index];
        }
    }
}