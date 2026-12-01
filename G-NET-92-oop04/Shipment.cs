namespace G_NET_92_oop04
{
    public partial class Shipment : ITrackable
    {
        #region Static Members (Fields, Constructor, Method)
        private static int _totalShipmentsCreated;
        public static int TotalShipmentsCreated => _totalShipmentsCreated;

        static Shipment()
        {
            _totalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return _totalShipmentsCreated;
        }
        #endregion

        #region Core Properties & Constructor
        public string TrackingCode { get; set; } = string.Empty;
        public string ShipmentType { get; set; } = "Standard";
        public decimal Weight { get; set; }
        public DeliveryAddress Address { get; set; } = new DeliveryAddress("Cairo");

        public virtual decimal EstimatedCost => Weight * 10m;

        public Shipment()
        {
            _totalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string shipmentType, decimal weight, DeliveryAddress? address = null)
        {
            TrackingCode = trackingCode;
            ShipmentType = shipmentType;
            Weight = weight;
            Address = address ?? new DeliveryAddress("Cairo");
            _totalShipmentsCreated++;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking: {TrackingCode} | Type: {ShipmentType} | Weight: {Weight} KG | City: {Address.City} | Status: {TrackingStatus}");
        }
        #endregion

        #region Object Copying (CopyShipment, ShallowCopy, DeepCopy)
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Address = Address?.Clone() ?? new DeliveryAddress();
            return copy;
        }
        #endregion

        #region Partial Method Declaration
        partial void OnTrackingStatusChanged(string newStatus);
        #endregion
    }
}