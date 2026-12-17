
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05
{
    internal abstract partial class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public static int TotalShipmentsCreated = 0;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }

            private set
            {
                trackingCode = !string.IsNullOrWhiteSpace(value) ? value : trackingCode;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                description = !string.IsNullOrWhiteSpace(value)
                    ? value
                    : description;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                weight = value > 0 ? value : weight;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }

            private set
            {
                deliveryFee = value > 0 ? value : deliveryFee;
            }
        }

        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode)
            : this(
                  trackingCode, "UNKNOWN", 1, 50,
                  new DeliveryAddress("main city", "main street", 1)
                  )
        {
        }

        public Shipment(
            string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

            TotalShipmentsCreated++;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public abstract void PrintShipment();

        public abstract Shipment CopyShipment();

        public Shipment ShallowCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();

            TotalShipmentsCreated++;

            return copy;
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();

            copy.Destination = new DeliveryAddress(
                Destination.City,
                Destination.Street,
                Destination.BuildingNumber
            );

            TotalShipmentsCreated++;

            return copy;
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }


    }
}
