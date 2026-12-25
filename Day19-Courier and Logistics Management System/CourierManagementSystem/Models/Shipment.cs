using System;
using CourierManagement.Exceptions;

namespace CourierManagement.Models
{
    public class Shipment
    {
        public string ShipmentId { get; set; }

        public string SenderName { get; set; }

        public string ReceiverName { get; set; }

        public string Source { get; set; }

        public string Destination { get; set; }

        public double Weight { get; set; }

        public DateTime BookingDate { get; set; }

        public string DeliveryStatus { get; set; }

        public Shipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight)
        {
            if (weight <= 0 || weight > 50)
            {
                throw new InvalidWeightException(
                    "Package weight must be greater than 0 and not exceed 50 kg."
                );
            }

            if (string.IsNullOrWhiteSpace(destination) ||
                string.IsNullOrWhiteSpace(source) ||
                source.Equals(destination, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDestinationException(
                    "Please provide a valid shipment destination."
                );
            }

            ShipmentId = shipmentId;
            SenderName = senderName;
            ReceiverName = receiverName;
            Source = source;
            Destination = destination;
            Weight = weight;

            BookingDate = DateTime.Now;
            DeliveryStatus = "Booked";
        }

        public virtual decimal CalculateDeliveryCharge()
        {
            return (decimal)Weight * 50;
        }

        public virtual void DisplayShipmentDetails()
        {
            Console.WriteLine("Shipment ID       : " + ShipmentId);
            Console.WriteLine("Sender Name       : " + SenderName);
            Console.WriteLine("Receiver Name     : " + ReceiverName);
            Console.WriteLine("Source            : " + Source);
            Console.WriteLine("Destination       : " + Destination);
            Console.WriteLine("Package Weight    : " + Weight + " kg");
            Console.WriteLine("Booking Date      : " + BookingDate);
            Console.WriteLine("Delivery Status   : " + DeliveryStatus);
        }

        public virtual void UpdateDeliveryStatus(string status)
        {
            DeliveryStatus = status;
        }
    }
}