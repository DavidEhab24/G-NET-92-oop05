using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_92_oop04
{
    #region Shipment Tracking Partial Part
    public partial class Shipment
    {
        public string TrackingStatus { get; private set; } = "In Transit";

        public bool GetTrackingStatus()
        {
            return !string.IsNullOrWhiteSpace(TrackingStatus);
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
    #endregion
}
