
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public ExpressShipment(string trackingCode) : base(trackingCode)
        {
        }

        public ExpressShipment(ExpressShipment shipment)
            : base(
                shipment.TrackingCode,
                shipment.Description,
                shipment.Weight,
                shipment.DeliveryFee,
                shipment.Destination)
        {
            ExtraFee = shipment.ExtraFee;
        }

        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        public override Shipment CopyShipment()
        {
            return new ExpressShipment(this);
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
