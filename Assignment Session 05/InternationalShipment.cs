
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public InternationalShipment(string trackingCode) : base(trackingCode)
        {
        }

        public InternationalShipment(InternationalShipment shipment)
            : base(
                shipment.TrackingCode,
                shipment.Description,
                shipment.Weight,
                shipment.DeliveryFee,
                shipment.Destination)
        {
            DestinationCountry = shipment.DestinationCountry;
            CustomsFee = shipment.CustomsFee;
        }

        private string destinationCountry;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        private decimal customsFee;

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        public override Shipment CopyShipment()
        {
            return new InternationalShipment(this);
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
