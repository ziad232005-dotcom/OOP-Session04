using static OOP_Session04.Class1;

namespace OOP_Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions

            // Q1 Abstraction

            // a) What is Abstraction in Object-Oriented Programming?

            // Abstraction is a concept in Object-Oriented Programming (OOP)
            // that focuses on showing essential features of an object
            // while hiding unnecessary implementation details.
            // It helps simplify complex systems and makes code easier to understand.
            //الـ Abstraction معناها إننا نظهر للمستخدم الحاجات المهمة بس، ونخفي تفاصيل تنفيذ الكود اللي مش محتاج يعرفها.
            //--------------*****------------------

            // b) Why is abstraction considered one of the four pillars of OOP?

            // Abstraction is considered one of the four pillars of OOP
            // because it allows developers to focus on important details
            // while hiding unnecessary information.
            // This makes code easier to maintain, understand, and reuse.
            //بتعتبر الـ Abstraction واحدة من  الأربعة للـ OOP لأنها بتخلي المطورين يركزوا على التفاصيل المهمة ويخفيوا المعلومات اللي مش ضرورية، وده بيخلي الكود أسهل في الصيانة والفهم وإعادة الاستخدام.
            //--------------*****------------------

            // Q2 Abstract Classes vs. Interfaces

            // a) What is the difference between an Abstract Class and an Interface?

            // Abstract Class:
            // 1. An abstract class can have abstract methods and concrete methods.
            // 2. It can have fields, properties, and constructors.
            // 3. It is used as a common base class for related classes.
            // الـ Abstract Class معناها إننا ممكن نعرف فيها Methods Abstract وConcrete، وكمان ممكن يكون فيها Fields وProperties وConstructors، وبتستخدم كـ Base Class مشترك للكلاسات اللي ليها علاقة ببعض.
            // Interface:
            // 1. An interface defines methods and properties that a class must implement.
            // 2. It cannot have instance fields or constructors.
            // 3. It is used to define a contract that different classes can follow.
            // الـ Interface معناها إننا بنعرف فيها Methods وProperties اللي لازم الكلاس ينفذها، ومش ممكن يكون فيها Instance Fields أو Constructors، وبتستخدم لتعريف Contract مختلف الكلاسات ممكن تتبعه.
            //--------------*****------------------

            // b) When would you choose an Interface instead of an Abstract Class?

            // I would choose an Interface when different classes need
            // to implement the same behavior, even if they do not have
            // the same base class.
            // It also allows a class to implement multiple interfaces.

            //--------------*****------------------

            // c) Can a class inherit from multiple abstract classes?
            // Can it implement multiple interfaces?

            // NO, a class cannot inherit from multiple abstract classes
            // in C# because it supports single inheritance.

            // YES, a class can implement multiple interfaces,
            // allowing it to follow multiple contracts.
            //الـ C# مش بيدعم الـ Multiple Inheritance، يعني مش ممكن الكلاس يرث من أكتر من Abstract Class، لكن ممكن ينفذ أكتر من Interface، وده بيسمحله يتبع أكتر من Contract.
            #endregion

            #region Part 02 — Practical 

            #region Create Objects

            Driver driver = new Driver("Ahmed Mohamed");

            DeliveryCenter center = new DeliveryCenter("Delivery Center", driver);

            DeliveryAddress address = new DeliveryAddress("Cairo", "Nasr City", 10);

            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, address);

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, address, 30);

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, address, "Germany", 100);

            #endregion

            #region Add Shipments

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            #endregion

            #region Print Delivery Center

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            center.PrintAllShipments();

            #endregion

            #region Tracking Status

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine();

            center.PrintTrackingStatuses();

            #endregion

            #region Insurance

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine();

            DeliveryReport report = new DeliveryReport();

            Console.Write("Standard Shipment Insurance : ");
            report.PrintInsurance(standard);

            Console.WriteLine();

            Console.Write("Express Shipment Insurance : ");
            report.PrintInsurance(express);

            Console.WriteLine();

            Console.Write("International Shipment Insurance : ");
            report.PrintInsurance(international);

            #endregion

            #region Interface Polymorphism

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("ITrackable[] Array");
            Console.WriteLine();

            ITrackable[] trackableShipments = { standard, express, international };

            foreach (ITrackable shipment in trackableShipments)
            {
                report.PrintShipment(shipment);
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("IInsurable[] Array");
            Console.WriteLine();

            IInsurable[] insurableShipments = { standard, express, international };

            foreach (IInsurable shipment in insurableShipments)
            {
                report.PrintInsurance(shipment);
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion
            #endregion

        }
    }
}