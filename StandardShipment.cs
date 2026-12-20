using Assignment4_oop;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4__
{
    internal class StandardShipment : Shipment, ITrackable , IInsurable
    {
        public StandardShipment(string code,string shipmentDescription,
            decimal shipmentWeight,
            decimal fee,
            DeliveryAddress address 
            ) : base(code, shipmentDescription, shipmentWeight,
                fee , address)
        {
        }
        public string GetTrackingStatus()
        {
            return "shipment" + TrackingCode + "is Ready.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description : " + Description);
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
}
