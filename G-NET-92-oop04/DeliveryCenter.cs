namespace G_NET_92_oop04
{
    #region DeliveryCenter Update
    internal class DeliveryCenter
    {
        private readonly string _centerName;
        private readonly List<Shipment> _shipments = new();

        public DeliveryCenter(string centerName)
        {
            _centerName = centerName;
        }

        internal void AddShipment(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            _shipments.Add(shipment);
        }

        internal void AddShipment(StandardShipment standardShipment)
        {
            if (standardShipment == null)
                throw new ArgumentNullException(nameof(standardShipment));

            _shipments.Add(standardShipment);
        }

        internal void AddShipment(InternationalShipment internationalShipment)
        {
            if (internationalShipment == null)
                throw new ArgumentNullException(nameof(internationalShipment));

            _shipments.Add(internationalShipment);
        }

        internal void AddShipment(ExpressShipment expressShipment)
        {
            if (expressShipment == null)
                throw new ArgumentNullException(nameof(expressShipment));

            _shipments.Add(expressShipment);
        }

        internal void PrintAllShipments()
        {
            Console.WriteLine($"--- {_centerName} Shipments ({_shipments.Count}) ---");
            foreach (var shipment in _shipments)
            {
                shipment.PrintShipment();
            }
        }
    }
    #endregion
}