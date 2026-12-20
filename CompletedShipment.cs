using Assignment4__;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment5__
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string code, string description,
            decimal weight, decimal fee, DeliveryAddress address)
            : base(code, description, weight, fee, address)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
        }
    }
}
