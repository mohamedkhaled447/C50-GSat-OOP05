namespace OOP_Session05
{
    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine(new string('=', 45));
        }

        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Delivery Center");
            PrintSeparator();
        }
    }

    public class DeliveryAddress
    {
        public string City { get; set; } = "Cairo";
        public string Street { get; set; } = string.Empty;
    }

    public partial class Shipment
    {
        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public string TrackingCode { get; set; } = string.Empty;
        public string ShipmentType { get; set; } = "Standard";
        public double Weight { get; set; }
        public DeliveryAddress Address { get; set; } = new DeliveryAddress();
        public virtual double EstimatedCost => Weight * 10;

        public Shipment()
        {
            TotalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

        public Shipment CopyShipment() => DeepCopy();

        public Shipment ShallowCopy() => (Shipment)MemberwiseClone();

        public Shipment DeepCopy()
        {
            var copy = (Shipment)MemberwiseClone();
            copy.Address = new DeliveryAddress
            {
                City = Address.City,
                Street = Address.Street
            };
            return copy;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"{TrackingCode} | {ShipmentType} | {Weight} KG | {TrackingStatus} | {Address.City}");
        }
    }

    public partial class Shipment
    {
        public string TrackingStatus { get; private set; } = "In Transit";

        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus() => TrackingStatus;

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return string.Equals(shipment.TrackingStatus, "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle();

            var shipment1 = new Shipment { TrackingCode = "SH001", ShipmentType = "Standard", Weight = 3, Address = new DeliveryAddress { City = "Cairo" } };
            var shipment2 = new Shipment { TrackingCode = "SH002", ShipmentType = "Express", Weight = 2, Address = new DeliveryAddress { City = "Cairo" } };
            var shipment3 = new Shipment { TrackingCode = "SH003", ShipmentType = "International", Weight = 8, Address = new DeliveryAddress { City = "Cairo" } };

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            Shipment assigned = shipment1;
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, assigned)}");

            Shipment shallow = shipment1.ShallowCopy();
            shallow.Address.City = "Giza";
            Console.WriteLine($"Shallow - Original: {shipment1.Address.City}, Copied: {shallow.Address.City}, Same Address: {ReferenceEquals(shipment1.Address, shallow.Address)}");

            shipment1.Address.City = "Cairo";
            Shipment deep = shipment1.DeepCopy();
            deep.Address.City = "Giza";
            Console.WriteLine($"Deep - Original: {shipment1.Address.City}, Copied: {deep.Address.City}, Same Address: {ReferenceEquals(shipment1.Address, deep.Address)}");

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine($"{shipment1.TrackingCode} Is Delivered : {shipment1.IsDelivered()}");

            shipment1.UpdateTrackingStatus("Out For Delivery");
            shipment3.UpdateTrackingStatus("Delivered");
            Console.WriteLine($"{shipment3.TrackingCode} Is Delivered : {shipment3.IsDelivered()}");
        }
    }
}
