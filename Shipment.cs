using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class Shipment
    {
        protected string TrackingCode;
        protected string Description;
        protected double Weight;
        protected decimal DeliveryFee;
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Weight = 1;
            DeliveryFee = 50;
            Description = "Unknown";
            Destination = default;
        }
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {

            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                TrackingCode = trackingCode;

            }
            if (!string.IsNullOrWhiteSpace(description))
            {
                Description = description;


            }

            if
                     (weight > 0)
            {
                Weight = weight;
            }
            if
                     (deliveryFee > 0)
            {
                DeliveryFee = deliveryFee;
            }
            Destination = destination;
        }


        //3.Add the following methods to Shipment:
        //• UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
        //• PrintShipment(): prints all shipment information, including the estimated cost.
        public DeliveryAddress Destination { get; set; }




        public string trackingCode
        {
            get
            { return TrackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    TrackingCode = value;
                }
            }
        }

        public string description
        {
            get { return Description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    Description = value;

                }
                ;
            }
        }

        public double weight
        {
            get { return Weight; }
            set
            {
                if
                      (value > 0)
                {
                    Weight = value;
                }
                ;
            }

        }
        public decimal deliveryFee
        {
            get { return DeliveryFee; }
            private set
            {
                if
                      (value > 0)
                {
                    DeliveryFee = value;
                }
                 ;
            }

        }
        public virtual double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + Weight * (double)5;
            }
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;

            }
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"DeliveryFee {DeliveryFee} ,Weight {Weight},Description {Description} ,EstimatedCost {EstimatedCost},TrackingCode {TrackingCode}");
        }
        public override string ToString()
        {
            return $"tracking code {TrackingCode} , description {Description}, weight {Weight} ,deliveryfee {DeliveryFee} ,destination" +
                $"{Destination}";

        }
        public void UpdateWeight(double _weight)
        {
            Weight = _weight;

        }
        public void UpdateWeight(double _weight, double extraWeight)
        {
            Weight = _weight + extraWeight;

        }


    }
}

