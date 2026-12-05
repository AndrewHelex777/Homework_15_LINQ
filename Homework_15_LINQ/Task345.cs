namespace Homework_15_LINQ
{
    class Phone
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public double Price { get; set; }
        public DateTime ReleaseDate { get; set; }
        public Phone(string n, string m, double p, DateTime rd)
        {
            Name = n;
            Manufacturer = m;
            Price = p;
            ReleaseDate = rd;
        }
        public override string ToString()
        {
            return $"Name: {Name}\nManufacturer: {Manufacturer}\nPrice: {Price}\nRelease date: {ReleaseDate.ToShortDateString()}\n";
        }
    }
    internal class Task345
    {
        static void Main(string[] args)
        {
            Phone[] p =
            {
                new Phone("iPhone 15", "Apple", 1200, new DateTime(2023, 9, 22)),
                new Phone("Samsung Galaxy S23", "Samsung", 850, new DateTime(2023, 2, 17)),
                new Phone("Redmi Note 12", "Xiaomi", 450, new DateTime(2023, 3, 23)),
                new Phone("iPhone 13", "Apple", 600, new DateTime(2021, 9, 24)),
                new Phone("Samsung Galaxy A14", "Samsung", 350, new DateTime(2023, 1, 12)),
                new Phone("Xiaomi Mi 11", "Xiaomi", 700, new DateTime(2021, 2, 8)),
                new Phone("Nokia G22", "Nokia", 250, new DateTime(2023, 3, 8))
            };
            Console.WriteLine("Phones:");
            foreach (var phone in p)
            {
                Console.WriteLine(phone);
            }

            int count = p.Count();
            Console.WriteLine($"\nCount of phones: {count}");

            int count100 = p.Count(i => i.Price > 100);
            Console.WriteLine($"Count of phones that cost more than 100: {count100}");

            int countFrom400To700 = p.Count(i => i.Price >= 400 && i.Price <= 700);
            Console.WriteLine($"Count of phones that cost from 400 to 700: {countFrom400To700}");

            string m = "Apple";
            int countByManufacturer = p.Count(i => i.Manufacturer == m);
            Console.WriteLine($"Count of phones from {m}: {countByManufacturer}\n");

            var minPrice = p.Aggregate((min, phone) => phone.Price < min.Price ? phone : min);
            Console.WriteLine($"\nMin price phone:\n{minPrice}");

            var maxPrice = p.Aggregate((max, phone) => phone.Price > max.Price ? phone : max);
            Console.WriteLine($"\nMax price phone:\n{maxPrice}");

            var oldest = p.Aggregate((old, phone) => phone.ReleaseDate.Date < old.ReleaseDate.Date ? phone : old);
            Console.WriteLine($"\nOldest phone:\n{oldest}");

            var newest = p.Aggregate((max, phone) => phone.ReleaseDate.Date > max.ReleaseDate.Date ? phone : max);
            Console.WriteLine($"\nNewest phone:\n{newest}");

            double avgPrice = p.Average(i => i.Price);
            Console.WriteLine($"\nAverage phone price: {avgPrice:F2}");

            var fiveMostExpensive = p.OrderByDescending(i => i.Price).Take(5);
            Console.WriteLine($"\nFive most expensive phones:");
            foreach (var phone in fiveMostExpensive)
            {
                Console.WriteLine(phone);
            }

            var fiveCheapest = p.OrderBy(i => i.Price).Take(5);
            Console.WriteLine($"\nFive least expensive phones:");
            foreach (var phone in fiveCheapest)
            {
                Console.WriteLine(phone);
            }

            var threeOldest = p.OrderBy(i => i.ReleaseDate).Take(3);
            Console.WriteLine($"\nThree oldest phones:");
            foreach (var phone in threeOldest)
            {
                Console.WriteLine(phone);
            }

            var threeNewest = p.OrderByDescending(i => i.ReleaseDate).Take(3);
            Console.WriteLine($"\nThree newest phones:");
            foreach (var phone in threeNewest)
            {
                Console.WriteLine(phone);
            }

            var manufacturerStats = p.GroupBy(i => i.Manufacturer);
            Console.WriteLine($"\nManufacturer stats:");
            foreach (var phone in manufacturerStats)
            {
                Console.WriteLine($"{phone.Key} - {phone.Count()}");
            }

            var modelStats = p.GroupBy(i => i.Name);
            Console.WriteLine($"\nName stats:");
            foreach (var phone in modelStats)
            {
                Console.WriteLine($"{phone.Key} - {phone.Count()}");
            }

            var yearStats = p.GroupBy(i => i.ReleaseDate.Year);
            Console.WriteLine($"\nYear stats:");
            foreach (var phone in yearStats)
            {
                Console.WriteLine($"{phone.Key} - {phone.Count()}");
            }
        }
    }
}
