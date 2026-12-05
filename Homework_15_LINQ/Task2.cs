namespace Homework_15_LINQ
{
    class Device : IEquatable<Device>
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public double Price { get; set; }
        public override string ToString()
        {
            return $"Name: {Name}, Manufacturer: {Manufacturer}, Price: {Price}\n";
        }
        public bool Equals(Device? other)
        {
            if (other == null)
                return false;
            return this.Manufacturer == other.Manufacturer;
        }
        public override bool Equals(object? obj) => Equals(obj as Device);
        public override int GetHashCode() => Manufacturer!.GetHashCode();

    }
    internal class Task2
    {
        static void Main(string[] args)
        {
            List<Device> d1 = new List<Device>()
            {
                new Device{ Name = "iPhone 15", Manufacturer = "Apple", Price = 35000 },
                new Device{ Name = "Galaxy S24", Manufacturer = "Samsung", Price = 32000 },
                new Device{ Name = "MacBook Air", Manufacturer = "Apple", Price = 45000 },
                new Device{ Name = "Redmi Note 13", Manufacturer = "Xiaomi", Price = 9000 }
            };
            List<Device> d2 = new List<Device>()
            {
                new Device{ Name = "iPad", Manufacturer = "Apple", Price = 25000 },
                new Device{ Name = "Galaxy Tab", Manufacturer = "Samsung", Price = 18000 },
                new Device{ Name = "Redmi Pad", Manufacturer = "Xiaomi", Price = 11000 },
                new Device{ Name = "ThinkPad", Manufacturer = "Lenovo", Price = 30000 }
            };

            Console.WriteLine("\nDevices 1: ");
            foreach (var d in d1)
                Console.Write(d);
            Console.WriteLine("\nDevices 2: ");
            foreach (var d in d2)
                Console.Write(d);

            var except = d1.Except(d2);
            Console.WriteLine("\nExcept:");
            foreach (var d in except)
                Console.Write(d);

            var intersect = d1.Intersect(d2);
            Console.WriteLine("\nIntersect:");
            foreach (var d in intersect)
                Console.Write(d);

            var union = d1.Union(d2);
            Console.WriteLine("\nUnion:");
            foreach (var d in union)
                Console.Write(d);
        }
    }
}
