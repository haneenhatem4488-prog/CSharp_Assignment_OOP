using Assignment4_oop;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4__
{
    internal class ExpressShipment : Shipment,ITrackable, IInsurable
    {
        private decimal extraFee;
        public decimal ExtraaFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }
        
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraaFee;
            }
        }
        public ExpressShipment(
            string code, string shipmentDescription,
            decimal shipmentWeight, decimal fee ,
            DeliveryAddress address,decimal extraFee
            ):base(code,shipmentDescription,shipmentWeight,fee, address)
        {
            ExtraaFee = extraFee;
        }
        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Out for Delivery.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Extra Fee : " + ExtraFee + " EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
        
}
