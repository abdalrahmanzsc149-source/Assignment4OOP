namespace Assignment4OOP
{
    internal class Program
    {
        static void Main()
        {
            /*
             Q1
  a. abstraction means hiding unnecessary details and showing only the important parts of an object
  b. it is one of the OOP pillars because it makes the code simpler and hides how things work internally

  Q2
  a. an abstract class can have fields, constructors, normal methods and abstract methods, but an interface mainly defines what a class should do
  b. we use an interface when different classes need to have the same behavior even if they are not from the same class hierarchy
  c. no, a class cannot inherit from more than one abstract class, but it can implement multiple interfaces
             */

                DeliveryAddress address1 =
                    new DeliveryAddress("Egypt", "Cairo", "Nasr City");

                DeliveryAddress address2 =
                    new DeliveryAddress("Egypt", "Giza", "Dokki");

                DeliveryAddress address3 =
                    new DeliveryAddress("Germany", "Berlin", "Berlin Street");

                StandardShipment standard =
                    new StandardShipment(
                        "SH001",
                        "Laptop",
                        5,
                        20,
                        address1
                    );

                ExpressShipment express =
                    new ExpressShipment(
                        "SH002",
                        "Phone",
                        2,
                        30,
                        address2,
                        30
                    );

                InternationalShipment international =
                    new InternationalShipment(
                        "SH003",
                        "Documents",
                        1,
                        50,
                        address3,
                        "Germany"
                    );

                DeliveryCenter center = new DeliveryCenter();

                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                center.PrintShipments();

                Console.WriteLine();

                center.PrintTrackingStatuses();

                Console.WriteLine();

                center.PrintInsuranceCosts();

                Console.WriteLine();
                Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

                Console.ReadKey();
            }
        }
    }


