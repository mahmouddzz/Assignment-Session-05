
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public CompletedShipment(CompletedShipment shipment)
            : base(
                shipment.TrackingCode,
                shipment.Description,
                shipment.Weight,
                shipment.DeliveryFee,
                shipment.Destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        public override Shipment CopyShipment()
        {
            return new CompletedShipment(this);
        }
    }
}
