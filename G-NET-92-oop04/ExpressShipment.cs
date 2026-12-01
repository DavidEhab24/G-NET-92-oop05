namespace G_NET_92_oop04
{
    #region ExpressShipment Compatibility
    internal partial class ExpressShipment : Shipment
    {
        private readonly string _v1;
        private readonly string _v2;
        private readonly decimal _v3;
        private readonly decimal _v4;
        private readonly decimal _v5;

        public ExpressShipment(string v1, string v2, decimal v3, decimal v4, decimal v5)
            : base(v1, "Express", v3, new DeliveryAddress("Cairo"))
        {
            _v1 = v1;
            _v2 = v2;
            _v3 = v3;
            _v4 = v4;
            _v5 = v5;
            Console.WriteLine("Express Shipment Created");
        }
    }
    #endregion
}