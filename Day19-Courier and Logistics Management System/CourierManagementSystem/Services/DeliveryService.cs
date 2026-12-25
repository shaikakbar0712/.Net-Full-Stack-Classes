using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Services
{
    public class DeliveryService
    {
        public void CompleteDelivery(IDeliverable deliverable)
        {
            deliverable.DeliverShipment();

            Console.WriteLine("Delivery completed successfully.");
        }

        public void TrackDelivery(ITrackable trackable)
        {
            trackable.TrackShipment();

            Console.WriteLine(
                "Current Location: " + trackable.GetCurrentLocation()
            );
        }
    }
}