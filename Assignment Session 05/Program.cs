namespace Assignment_Session_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Q1 Object Copying

            // A)) the reference is copied not the actual object Both variables point to the same object in memory
            // B)) no , because so both variables point to the same object in memory 
            // c)) copying an object creates a new object in memory with its own data so changes to one object do not affect the other However
            // copying a reference only copies the reference so both variables point to the same object and changes made through one variable affect the other

            #endregion

            #region Q2 Shallow Copy vs Deep Copy

            // A)) A Shallow Copy creates a new object and copies the values of its fields

            // B)) A Deep Copy creates a new object and recursively copies all its fields, including referenced objects

            // C)) When a Shallow Copy is created reference type members have their references copied instead of creating new objects
            //As a result both the original and copied objects share the same referenced objects in memory

            // D)) new copies of reference-type members are created

            // E)) when creating a copy of an employee record for editing without affecting the original data
            //It creates independent copies of nested objects such as the employee's address preventing changes to the copied object from affecting the original one


            #endregion

            #region Q3 Static Members

            // A)) A Static Field belongs to the class itself and is shared among all objects of that class
            //Instance Field belongs to each individual object, so every object has its own separate copy.

            // B)) A Static Method belongs to the class itself rather than individual objects 
            //It can be called using the class name without creating an object    ,,  No 

            // C)) A Static Constructor is used to initialize static members of a class it has no parameters or access modifiers
            //is executed automatically

            // D)) A Static Class is a class that contains only static members and is accessed directly using its class name
            // No 


            #endregion

            #region Q4 Extension Methods

            // A)) an Extension Method is a static method that allows adding new functionality to an existing type without modifying its original source code

            // B)) => This

            // C)) in static class 

            // D)) No 


            #endregion

            #region Q5 Partial Classes and Partial Methods

            // A)) A Partial Class allows a class definition to be split across multiple files using the partial keyword

            // B)) Because the code becomes large

            // C)) Partial Method is a method whose declaration and implementation can be defined in different parts of the same partial class It helps separate method declarations from their implementations

            // D)) the compiler removes its declaration


            #endregion





            #endregion


            #region 11 Main() Checklist


            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            StandardShipment shipment1 = new StandardShipment("SH001")
            {
                Description = "Laptop",
                Weight = 3,
                Destination = new DeliveryAddress("Cairo", "Nasr City", 10)
            };

            shipment1.UpdateDeliveryFee(100);

            ExpressShipment shipment2 = new ExpressShipment("SH002")
            {
                Description = "Mobile",
                Weight = 2,
                ExtraFee = 30,
                Destination = new DeliveryAddress("Giza", "Dokki", 15)
            };

            shipment2.UpdateDeliveryFee(150);

            InternationalShipment shipment3 = new InternationalShipment("SH003")
            {
                Description = "Electronics",
                Weight = 5,
                Destination = new DeliveryAddress("Cairo", "Maadi", 20),
                DestinationCountry = "USA",
                CustomsFee = 200
            };

            shipment3.UpdateDeliveryFee(250);

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment 04 - Delivery Center");
            DeliveryUtilities.PrintSeparator();

            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            center.AddShipment(shipment1);
            center.AddShipment(shipment2);
            center.AddShipment(shipment3);

            center.PrintAllShipments();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Statuses");
            DeliveryUtilities.PrintSeparator();

            center.PrintTrackingStatuses();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Delivery Reports");
            DeliveryUtilities.PrintSeparator();

            DeliveryReport report = new DeliveryReport();

            ITrackable[] trackableShipments =
            {
                shipment1,
                shipment2,
                shipment3
            };

            IInsurable[] insurableShipments =
            {
                shipment1,
                shipment2,
                shipment3
            };

            foreach (ITrackable shipment in trackableShipments)
            {
                report.PrintShipment(shipment);
            }

            foreach (IInsurable shipment in insurableShipments)
            {
                report.PrintInsurance(shipment);
            }

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Task 1 - Object Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment referenceShipment = shipment1;

            Console.WriteLine(
                $"Same Object: {ReferenceEquals(shipment1, referenceShipment)}"
            );

            Console.WriteLine(
                $"Total Shipments: {Shipment.GetTotalShipmentsCreated()}"
            );

            Shipment copiedShipment = shipment1.CopyShipment();

            Console.WriteLine(
                $"Copy Is Same Object: {ReferenceEquals(shipment1, copiedShipment)}"
            );

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Task 2 - Shallow Copy");
            DeliveryUtilities.PrintSeparator();

            Shipment shallowCopy = shipment1.ShallowCopy();

            Console.WriteLine(
                $"Same Shipment Object: {ReferenceEquals(shipment1, shallowCopy)}"
            );

            Console.WriteLine(
                $"Same Delivery Address: {ReferenceEquals(shipment1.Destination, shallowCopy.Destination)}"
            );

            Console.WriteLine($"Original City: {shipment1.Destination.City}");

            shallowCopy.Destination.City = "Alexandria";

            Console.WriteLine($"Original City After Change: {shipment1.Destination.City}");

            shipment1.Destination.City = "Cairo";

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Task 3 - Deep Copy");
            DeliveryUtilities.PrintSeparator();

            Shipment deepCopy = shipment1.DeepCopy();

            Console.WriteLine(
                $"Same Shipment Object: {ReferenceEquals(shipment1, deepCopy)}"
            );

            Console.WriteLine(
                $"Same Delivery Address: {ReferenceEquals(shipment1.Destination, deepCopy.Destination)}"
            );

            Console.WriteLine($"Original City: {shipment1.Destination.City}");

            deepCopy.Destination.City = "Giza";

            Console.WriteLine($"Original City After Change: {shipment1.Destination.City}");
            Console.WriteLine($"Deep Copy City: {deepCopy.Destination.City}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Task 4, 5, 6 - Static Members");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(
                $"Total Shipments Created: {Shipment.TotalShipmentsCreated}"
            );

            Console.WriteLine(
                $"GetTotalShipmentsCreated: {Shipment.GetTotalShipmentsCreated()}"
            );

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Task 8 - Extension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment3.GetSummary());

            Console.WriteLine(
                $"SH001 Is Delivered: {shipment1.IsDelivered()}"
            );

            Console.WriteLine(
                $"SH003 Is Delivered: {shipment3.IsDelivered()}"
            );

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Task 9, 10 - Partial Class and Partial Method");
            DeliveryUtilities.PrintSeparator();

            shipment1.UpdateTrackingStatus("Out For Delivery");

            Console.WriteLine(
                $"Shipment Tracking Status: {shipment1.GetTrackingStatus()}"
            );

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Final Shipment Counter");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(
                $"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}"
            );
            #endregion

        }
    }
}