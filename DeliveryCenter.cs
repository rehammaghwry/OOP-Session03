using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03
{
    internal class DeliveryCenter
    {
        private string CenterName;
        protected Shipment[] shipments;
        public Driver driver { get; set; }
        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }
        public DeliveryCenter(string centername)
        {
            CenterName = centername;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                { return shipments[index]; }
                return default;
                ;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)

                    shipments[index] = value;




            }

        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].trackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }

            }
            return false;   
           



        }

        public bool RemoveShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].trackingCode == shipment.trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;


        }
        //Modify PrintAllShipments() to loop through the array and simply call shipment.PrintShipment(); — no manual
        //type-checking.That single call resolving to a different method per object is dynamic binding.

        public void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                }

            }
        }
    }
}

