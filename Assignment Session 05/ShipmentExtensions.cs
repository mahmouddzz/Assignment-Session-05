using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05
{
    internal static class ShipmentExtensions
    {

        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");

            string trackingStatus = "Unknown";

            if (shipment is ITrackable trackable)
            {
                trackingStatus = trackable.GetTrackingStatus();

                string prefix = $"Shipment {shipment.TrackingCode} is ";

                if (trackingStatus.StartsWith(prefix))
                {
                    trackingStatus = trackingStatus.Substring(prefix.Length);
                    trackingStatus = trackingStatus.TrimEnd('.');
                }
            }

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {trackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment is ITrackable trackable)
            {
                return trackable.GetTrackingStatus().TrimEnd('.').EndsWith("Delivered");
            }

            return false;
    
        
    }
        }
}
