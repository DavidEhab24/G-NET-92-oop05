namespace G_NET_92_oop04
{
    #region InternationalShipment Compatibility
    internal partial class InternationalShipment : Shipment
    {
        private readonly string _v1;
        private readonly string _v2;
        private readonly decimal _v3;
        private readonly decimal _v4;
        private readonly string _v5;
        private readonly decimal _v6;

        public InternationalShipment(string v1, string v2, decimal v3, decimal v4, string v5, decimal v6)
            : base(v1, "International", v3, new DeliveryAddress("Cairo"))
        {
            _v1 = v1;
            _v2 = v2;
            _v3 = v3;
            _v4 = v4;
            _v5 = v5;
            _v6 = v6;
            Console.WriteLine("International Shipment Created");
        }
    }
    #endregion
}