using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class InternationalShipment : Shipment
    {

        private string destinationCountry;
        private decimal customsFee;
        public InternationalShipment(string trackingCode, string description, double weight,
        decimal deliveryFee, DeliveryAddress destination, string destcountry, decimal custfee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            destinationCountry = destcountry;

            customsFee = custfee;


        }
        public string DestinationCountry
        {
            get
            {

                return destinationCountry;
            }
            set

            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;

                }
            }
        }
        public decimal customsfee
        {
            get; set
            {
                if (value >= 0)
                {
                    customsFee = value;

                }
            }
        }
        public override double EstimatedCost
        {
            get
            {

                return (double)DeliveryFee + ((double)Weight * 5) + (double)customsFee;
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");

            Console.WriteLine($"DeliveryFee {DeliveryFee} ,Weight {Weight},Description {Description} ,EstimatedCost {EstimatedCost},TrackingCode {TrackingCode} ,destination country:{destinationCountry} ,  customsfee:{customsFee} ");

        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("customs reports generated");

        }


    }

}


