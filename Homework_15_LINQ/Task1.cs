namespace Homework_15_LINQ
{
    internal class Task1
    {
        static void Main(string[] args)
        {
            string[] countries1 = { "Ukraine", "Poland", "Germany", "France", "Italy", "Spain", "Poland" };
            string[] countries2 = { "Germany", "France", "Japan", "China", "USA" };
            Console.Write("\nCountries 1: ");
            foreach (var country in countries1)
                Console.Write($"{country} ");
            Console.Write("\nCountries 2: ");
            foreach (var country in countries2)
                Console.Write($"{country} ");

            Console.Write("\nExcept: ");
            var except = countries1.Except(countries2);
            foreach (var country in except)
                Console.Write($"{country} ");

            Console.Write("\nIntersect: ");
            var intersect = countries1.Intersect(countries2);
            foreach (var country in intersect)
                Console.Write($"{country} ");

            Console.Write("\nUnion: ");
            var union = countries1.Union(countries2);
            foreach (var country in union)
                Console.Write($"{country} ");

            Console.Write("\nDistinct (Countries 1): ");
            var distinct = countries1.Distinct();
            foreach (var country in distinct)
                Console.Write($"{country} ");
        }
    }
}
