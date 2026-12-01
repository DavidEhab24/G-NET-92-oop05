namespace G_NET_92_oop04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Title & Static Constructor Trigger
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments..");
            #endregion

            #region Creating Shipments & Static Counter
            Shipment shipment1 = new Shipment("SH001", "Standard", 3m, new DeliveryAddress("Cairo"));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment shipment2Express = new ExpressShipment("SH002", "Urgent", 2m, 15m, 10m);
            InternationalShipment shipment3Intl = new InternationalShipment("SH003", "Global", 8m, 25m, "AE", 50m);

            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();
            #endregion

            #region Reference Assignment vs Object Copying
            Console.WriteLine("Object Copying");
            Shipment assignedShipment = shipment1;
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object: {ReferenceEquals(shipment1, assignedShipment)}");

            Shipment copiedShipment = shipment1.CopyShipment();
            Console.WriteLine($"Copied Shipment   : {copiedShipment.TrackingCode}");
            Console.WriteLine($"Same Object (Copy): {ReferenceEquals(shipment1, copiedShipment)}");
            DeliveryUtilities.PrintSeparator();
            #endregion

            #region Shallow Copy Demonstration
            Console.WriteLine("Shallow Copy");
            Shipment shallowCopy = shipment1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopy.Address.City}");

            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Address.City = "Giza";

            Console.WriteLine($"Original Shipment Address: {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopy.Address.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(shipment1.Address, shallowCopy.Address)}");
            DeliveryUtilities.PrintSeparator();
            #endregion

            #region Deep Copy Demonstration
            shipment1.Address.City = "Cairo";
            Console.WriteLine("Deep Copy");
            Shipment deepCopy = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopy.Address.City}");

            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Address.City = "Giza";

            Console.WriteLine($"Original Shipment Address: {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopy.Address.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(shipment1.Address, deepCopy.Address)}");
            DeliveryUtilities.PrintSeparator();
            #endregion

            #region Extension Methods Demonstration
            Console.WriteLine("Extension Methods");
            shipment2Express.UpdateTrackingStatus("Out For Delivery");
            shipment3Intl.UpdateTrackingStatus("Delivered");

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2Express.GetSummary());
            Console.WriteLine(shipment3Intl.GetSummary());

            Console.WriteLine($"{shipment1.TrackingCode} Is Delivered: {shipment1.IsDelivered()}");
            Console.WriteLine($"{shipment3Intl.TrackingCode} Is Delivered: {shipment3Intl.IsDelivered()}");
            DeliveryUtilities.PrintSeparator();
            #endregion

            #region Static Utilities & Partial Method Demonstration
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Partial Method");
            shipment1.UpdateTrackingStatus("Out For Delivery");
            shipment1.UpdateTrackingStatus("Delivered");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Assignment Completed");
            #endregion
        }
    }
}