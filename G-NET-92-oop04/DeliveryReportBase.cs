namespace G_NET_92_oop04
{
    #region DeliveryReportBase Compatibility
    public class DeliveryReportBase
    {
        private const string StandardShipmentType = "StandardShipment";
        private const string ExpressShipmentType = "ExpressShipment";
        private const string InternationalShipmentType = "InternationalShipment";

        internal void PrintShipment(ITrackable shipment)
        {
            if (shipment == null)
                return;

            Console.WriteLine(shipment.GetTrackingStatus());
        }
    }
    #endregion
}