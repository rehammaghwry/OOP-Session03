using System.Drawing;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace oop_session03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region question1
            //1 Overloading, Overriding, and Binding
            //   a) What is the difference between Method Overloading and Method Overriding?
            //b) What is the difference between Static Binding and Dynamic Binding?
            //sol a)
            //overloading : one person, different many tasks. same func name but different parameters==> static poly
            //overriding:many people, same task "inheritance". same func name but different implementation==> dynamic poly
            //sol b)
            //static :compile time ,faster, ref type decides
            //dynamic: run time , slower , object type decides
            #endregion
            #region question 2
            //  Q2 Sealed Classes and Methods
            //a) What is the purpose of the sealed keyword when applied to a class?
            //sol:
            //sealed keyword make the class cannot be inherited it can only inherit from another class
            //b) What is the difference between a sealed class and a sealed method?
            //sol :
            //sealed class make it cannot be iherited but sealed method make the method can be inherited but you cannot override it
            //and it mast come with override word , and in a derived class and it's not prevent access or hiding it's just overriding 
            //c) Can a sealed method be overridden? Why?
            //no , it prevent it , it blocks overriding 

            #endregion
            //            10 Main() Checklist
            //☐ a.Create a Driver.
            //☐ b.Create a DeliveryCenter.
            //☐ c.Assign the Driver to the DeliveryCenter.
            //☐ d.Create one StandardShipment.
            //☐ e.Create one ExpressShipment.
            //☐ f.Create one InternationalShipment.
            //☐ g.Add all shipments to the DeliveryCenter.


            //☐ h.Print all shipments using PrintAllShipments().
            //☐ i.Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            //☐ j.Demonstrate both versions of UpdateWeight().


            //☐ k.Build a Shipment[] holding mixed types and print all of them in a loop.
            //☐ l.Demonstrate the sealed class and sealed method(comments or code).
            Driver driver = new Driver(50308066, 01072585994, "ahmed mohamed");
            DeliveryCenter deliveryCenter = new DeliveryCenter("delivery center");
            deliveryCenter.driver = driver;
            StandardShipment standardShip = new StandardShipment("laptop", "SH001", 3, 80,
                new DeliveryAddress("cairo", "tahrir street", 157));
            ExpressShipment expressShip = new ExpressShipment("SH002", "Mopile phone", 2, 60, new DeliveryAddress("alex", "montazah", 2), 35);

            InternationalShipment interShip = new InternationalShipment("SH003", "television", 8, 120, new DeliveryAddress("munich", "maxvorstadt", 22), "Germany", 100);
            deliveryCenter.AddShipment(expressShip);
            deliveryCenter.AddShipment(interShip);
            deliveryCenter.AddShipment(standardShip);
            deliveryCenter.PrintAllShipments();
            Console.WriteLine();

            Console.WriteLine("------------------Printing Using DeliveryHelper...-------------------");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(expressShip);
            DeliveryHelper.PrintShipmentDetails(interShip);
            DeliveryHelper.PrintShipmentDetails(standardShip);
            Console.WriteLine();

            Console.WriteLine("--------Updated Weight----------");
            Console.WriteLine();
            Console.WriteLine($"original weight :{standardShip.weight}");
            standardShip.UpdateWeight(8);
            Console.WriteLine($"standard weight: , {standardShip.weight}");
            Console.WriteLine();
            Console.WriteLine("--------Updated Weight after adding extra weight----------");

            Console.WriteLine($"original standard weight: , {standardShip.weight}");

            expressShip.UpdateWeight(2, 4);
            Console.WriteLine($"standard weight: ,{standardShip.weight}");

            Console.WriteLine();
            Console.WriteLine("Printing Using Shipment[]...");


            Shipment[] mixShipments =
            {
standardShip,
expressShip,
interShip

            };
            foreach (Shipment shipment in mixShipments)
            {
                shipment.PrintShipment();
            }
            CompletedShipment completedShip = new CompletedShipment("SH001", "laptop", 4, 70, new DeliveryAddress("cairo", "zamalek", 5));
            PriorityInternationalShipment priorityInternationalShipment = new PriorityInternationalShipment("SH003", "television",
                8, 120, new DeliveryAddress("munich", "maxvorstadt", 22), "Germany", 100);

            priorityInternationalShipment.GenerateCustomsReport();
        }
    }
}