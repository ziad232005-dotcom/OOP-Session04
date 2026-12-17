using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class Class1
    {
        #region DeliveryAddress

        public struct DeliveryAddress
        {
            public string City;
            public string Street;
            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {
                return BuildingNumber + " " + Street + ", " + City;
            }
        }

        #endregion

        #region Interfaces

        public interface ITrackable
        {
            string GetTrackingStatus();
        }

        public interface IInsurable
        {
            decimal CalculateInsurance();
        }

        #endregion

        #region Shipment

        public abstract class Shipment
        {
            private string trackingCode = "Unknown";
            private string description = "Unknown";
            private decimal weight = 1;
            private decimal deliveryFee = 50;

            public string TrackingCode
            {
                get {
                    return trackingCode;
                }
            }

            public string Description
            {
                get { 
                    return description;
                }

                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public decimal Weight
            {
                get { 
                    return weight; 
                }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { 
                    return deliveryFee;
                }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public abstract decimal EstimatedCost { get; }

            public abstract void PrintShipment();

            public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50,new DeliveryAddress("Unknown", "Unknown", 0))
            {

            }

            public Shipment(string trackingCode, string description,decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                if (!string.IsNullOrWhiteSpace(trackingCode))
                    
               this.trackingCode = trackingCode;

                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public void UpdateWeight(decimal newWeight)
            {
                if (newWeight > 0)
                    Weight = newWeight;
            }

            public void UpdateWeight(decimal newWeight, decimal packingWeight)
            {
                if (newWeight > 0 && packingWeight >= 0)
                    Weight = newWeight + packingWeight;
            }
        }

        #endregion

        #region StandardShipment

        public class StandardShipment : Shipment, ITrackable, IInsurable
        {
            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public StandardShipment(string trackingCode, string description,
                decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment");
                Console.WriteLine();
                Console.WriteLine("Tracking Code : " + TrackingCode);
                Console.WriteLine("Description   : " + Description);
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }

            public string GetTrackingStatus()
            {
                return "Shipment " + TrackingCode + " is Ready.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.05m;
            }
        }

        #endregion

        #region ExpressShipment

        public class ExpressShipment : Shipment, ITrackable, IInsurable
        {
            private decimal extraFee;

            public decimal ExtraFee
            {
                get { return extraFee; }
                set
                {
                    if (value >= 0)
                        extraFee = value;
                }
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            }

            public ExpressShipment(string trackingCode, string description,
                decimal weight, decimal deliveryFee, DeliveryAddress destination,
                decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                Console.WriteLine("Tracking Code : " + TrackingCode);
                Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }

            public string GetTrackingStatus()
            {
                return "Shipment " + TrackingCode + " is Out for Delivery.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.08m;
            }
        }

        #endregion

        #region InternationalShipment

        public class InternationalShipment : Shipment, ITrackable, IInsurable
        {
            private string destinationCountry = "Unknown";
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
                    if (value >= 0)
                        customsFee = value;
                }
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            public InternationalShipment(string trackingCode, string description,
                decimal weight, decimal deliveryFee, DeliveryAddress destination,
                string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                Console.WriteLine();
                Console.WriteLine("Tracking Code       : " + TrackingCode);
                Console.WriteLine("Destination Country : " + DestinationCountry);
                Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
            }

            public string GetTrackingStatus()
            {
                return "Shipment " + TrackingCode + " has been Delivered.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.12m;
            }

            public virtual void GenerateCustomsReport()
            {
                Console.WriteLine("Customs Report for " + TrackingCode);
            }
        }

        #endregion

        #region Other Assignment 03 Classes

        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string trackingCode, string description,
                decimal weight, decimal deliveryFee, DeliveryAddress destination,
                string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee,
                      destination, destinationCountry, customsFee)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine("Priority Customs Report for " + TrackingCode);
            }
        }

        public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
        {
            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public CompletedShipment(string trackingCode, string description,
                decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Completed Shipment");
                Console.WriteLine("Tracking Code : " + TrackingCode);
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }

            public string GetTrackingStatus()
            {
                return "Shipment " + TrackingCode + " has been Completed.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.05m;
            }
        }

        public class Driver
        {
            public string DriverName { get; set; }

            public Driver(string driverName)
            {
                DriverName = driverName;
            }
        }

        #endregion

        #region DeliveryCenter

        public class DeliveryCenter
        {
            private Shipment[] shipments = new Shipment[20];
            private int count = 0;

            public string CenterName { get; set; }

            public Driver CenterDriver { get; set; }

            public DeliveryCenter(string centerName, Driver driver)
            {
                CenterName = centerName;
                CenterDriver = driver;
            }

            public void AddShipment(Shipment shipment)
            {
                if (shipment != null && count < shipments.Length)
                {
                    shipments[count] = shipment;
                    count++;
                }
            }

            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < count)
                        return shipments[index];

                    return null;
                }
                set
                {
                    if (index >= 0 && index < count)
                        shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                            return shipments[i];
                    }

                    return null;
                }
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < count - 1; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }

                        count--;
                        return true;
                    }
                }

                return false;
            }

            public void PrintAllShipments()
            {
                for (int i = 0; i < count; i++)
                {
                    if (i > 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine("------------------------------------------");
                        Console.WriteLine();
                    }

                    shipments[i].PrintShipment();
                }
            }

            public void PrintTrackingStatuses()
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i] is ITrackable trackable)
                    {
                        Console.WriteLine(trackable.GetTrackingStatus());
                        Console.WriteLine();
                    }
                }
            }

            public void PrintShipmentDetails(Shipment shipment)
            {
                if (shipment != null)
                    shipment.PrintShipment();
            }
        }

        #endregion

        #region DeliveryHelper and DeliveryReport

        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                if (shipment != null)
                    shipment.PrintShipment();
            }
        }

        public class DeliveryReport
        {
            public void PrintShipment(ITrackable shipment)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            public void PrintInsurance(IInsurable shipment)
            {
                Console.WriteLine(shipment.CalculateInsurance() + " EGP");
            }
        }

        #endregion
    }
}