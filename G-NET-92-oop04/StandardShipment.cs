namespace G_NET_92_oop04
{
    #region StandardShipment Compatibility
    internal class StandardShipment : Shipment
    {
        private readonly string _v1;
        private readonly string _v2;
        private readonly decimal _v3;
        private readonly decimal _v4;

        public StandardShipment(string v1, string v2, decimal v3, decimal v4)
            : base(v1, "Standard", v3, new DeliveryAddress("Cairo"))
        {
            _v1 = v1;
            _v2 = v2;
            _v3 = v3;
            _v4 = v4;
            Console.WriteLine("Standard Shipment Created");
        }
    }
    #endregion
}