using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight,
        decimal deliveryFee, DeliveryAddress destination, string destcountry, decimal custfee) : base(trackingCode, description,
            weight, deliveryFee, destination, destcountry, custfee)
        {

        }
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("priority customs reports generated");
        }
    }
}
