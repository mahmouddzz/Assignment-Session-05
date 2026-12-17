using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05
{
    internal abstract partial class Shipment
    {
        private string trackingStatus = "Ready";

        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus()
        {
            return trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                trackingStatus = newStatus;

                OnTrackingStatusChanged(newStatus);
            }
        }
    }
}