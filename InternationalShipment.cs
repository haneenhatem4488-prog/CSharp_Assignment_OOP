using Assignment4_oop;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4__
{
    internal class InternationalShipment : Shipment,ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value > 0)
                    customsFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public InternationalShipment(string code,
            string shipmentDescription, decimal shipmentWeight,
            decimal fee, DeliveryAddress adress, string country,
            decimal customFee) : base(code, shipmentDescription,
                shipmentWeight, fee,adress)
        {
            DestinationCountry = country;
            CustomsFee = customFee;
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Delivered.";
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee);
        }

    }
}
