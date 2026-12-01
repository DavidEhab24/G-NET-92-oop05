using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_92_oop04
{
    #region DeliveryUtilities Static Class
    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine(new string('=', 30));
        }

        public static void PrintSystemTitle(string title = "Smart Delivery Management System")
        {
            Console.WriteLine(title);
        }
    }
    #endregion
}