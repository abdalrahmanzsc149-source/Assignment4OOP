using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4OOP
{
    public class DeliveryCenter
    {
        private List<Shipment> shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            shipments.Add(shipment);
        }

        public void PrintShipments()
        {
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==============================");

            foreach (Shipment item in shipments)
            {
                item.PrintShipment();
                Console.WriteLine("------------------------------");
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==============================");

            foreach (ITrackable item in shipments)
            {
                Console.WriteLine(item.GetTrackingStatus());
            }
        }

        public void PrintInsuranceCosts()
        {
            Console.WriteLine();
            Console.WriteLine("Insurance");
            Console.WriteLine("==============================");

            foreach (IInsurable item in shipments)
            {
                Console.WriteLine(item.GetType().Name + " Insurance : " +
                    item.CalculateInsurance() + " EGP");
            }
        }
    }
}