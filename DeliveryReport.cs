using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4_oop
{
    internal class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string shipmentName = shipment.GetType().Name
                .Replace("Shipment", " Shipment");

            Console.WriteLine(
                shipmentName + " Insurance : "
                + shipment.CalculateInsurance().ToString("F2")
                + " EGP");
        }
    }
}
