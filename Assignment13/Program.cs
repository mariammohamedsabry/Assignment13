namespace ASSLINQ
{
    // Custom comparer for Grouping Q3: words made of the same characters are "equal" (anagrams)
    class AnagramEqualityComparer : IEqualityComparer<string>
    {
        private static string Normalize(string s)
        {
            return new string(s.Trim().OrderBy(c => c).ToArray());
        }

        public bool Equals(string? x, string? y)
        {
            if (x is null || y is null) return x is null && y is null;
            return Normalize(x) == Normalize(y);
        }

        public int GetHashCode(string obj)
        {
            return Normalize(obj).GetHashCode();
        }
    }

    internal class Program
    {
        static void Print<T>(IEnumerable<T> items)
        {
            foreach (T item in items)
                Console.WriteLine(item);
        }

        static void Title(string text)
        {
            Console.WriteLine($"\n--- {text} ---");
        }

        // last three characters of a name (or the whole name if it is shorter)
        static string LastThree(string name)
        {
            return name.Substring(Math.Max(0, name.Length - 3));
        }

        static void Main(string[] args)
        {
            List<Product> products = ListGenerators.ProductList;
            List<Customer> customers = ListGenerators.CustomerList;

            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            string[] words = File.ReadAllLines("dictionary_english.txt");

            #region LINQ - Element Operators
            Console.WriteLine("\n================ LINQ - Element Operators ================");

            Title("Element 1: first product out of stock");
            Console.WriteLine(products.First(p => p.UnitsInStock == 0));

            Title("Element 2: first product with Price > 1000 (or null)");
            Product? expensive = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(expensive?.ToString() ?? "null");

            Title("Element 3: second number greater than 5");
            Console.WriteLine(arr.Where(n => n > 5).Skip(1).First());
            #endregion

            #region LINQ - Aggregate Operators
            Console.WriteLine("\n================ LINQ - Aggregate Operators ================");

            Title("Aggregate 1: number of odd numbers");
            Console.WriteLine(arr.Count(n => n % 2 != 0));

            Title("Aggregate 2: customers and their orders count");
            Print(customers.Select(c => new { c.CustomerID, c.CustomerName, OrdersCount = c.Orders.Length }));

            Title("Aggregate 3: categories and products count");
            Print(products.GroupBy(p => p.Category)
                          .Select(g => new { Category = g.Key, ProductsCount = g.Count() }));

            Title("Aggregate 4: sum of numbers");
            Console.WriteLine(arr.Sum());

            Title("Aggregate 5: total characters of all words");
            Console.WriteLine(words.Sum(w => (long)w.Length));

            Title("Aggregate 6: shortest word length");
            Console.WriteLine(words.Min(w => w.Length));

            Title("Aggregate 7: longest word length");
            Console.WriteLine(words.Max(w => w.Length));

            Title("Aggregate 8: average word length");
            Console.WriteLine(words.Average(w => w.Length));

            Title("Aggregate 9: total units in stock for each category");
            Print(products.GroupBy(p => p.Category)
                          .Select(g => new { Category = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) }));

            Title("Aggregate 10: cheapest price in each category");
            Print(products.GroupBy(p => p.Category)
                          .Select(g => new { Category = g.Key, CheapestPrice = g.Min(p => p.UnitPrice) }));

            Title("Aggregate 11: products with the cheapest price in each category (let)");
            var cheapestProducts = from p in products
                                   group p by p.Category into g
                                   let minPrice = g.Min(p => p.UnitPrice)
                                   select new
                                   {
                                       Category = g.Key,
                                       CheapestProducts = g.Where(p => p.UnitPrice == minPrice)
                                   };
            foreach (var item in cheapestProducts)
            {
                Console.WriteLine($"Category: {item.Category}");
                foreach (Product p in item.CheapestProducts)
                    Console.WriteLine($"   {p}");
            }

            Title("Aggregate 12: most expensive price in each category");
            Print(products.GroupBy(p => p.Category)
                          .Select(g => new { Category = g.Key, MostExpensivePrice = g.Max(p => p.UnitPrice) }));

            Title("Aggregate 13: products with the most expensive price in each category (let)");
            var expensiveProducts = from p in products
                                    group p by p.Category into g
                                    let maxPrice = g.Max(p => p.UnitPrice)
                                    select new
                                    {
                                        Category = g.Key,
                                        MostExpensiveProducts = g.Where(p => p.UnitPrice == maxPrice)
                                    };
            foreach (var item in expensiveProducts)
            {
                Console.WriteLine($"Category: {item.Category}");
                foreach (Product p in item.MostExpensiveProducts)
                    Console.WriteLine($"   {p}");
            }

            Title("Aggregate 14: average price of each category's products");
            Print(products.GroupBy(p => p.Category)
                          .Select(g => new { Category = g.Key, AveragePrice = g.Average(p => p.UnitPrice) }));
            #endregion

            #region LINQ - Set Operators
            Console.WriteLine("\n================ LINQ - Set Operators ================");

            Title("Set 1: unique category names");
            Print(products.Select(p => p.Category).Distinct());

            var productLetters = products.Select(p => p.ProductName[0]);
            var customerLetters = customers.Select(c => c.CustomerName[0]);

            Title("Set 2: unique first letters from product and customer names");
            Print(productLetters.Union(customerLetters));

            Title("Set 3: common first letters of product and customer names");
            Print(productLetters.Intersect(customerLetters));

            Title("Set 4: product first letters that are not customer first letters");
            Print(productLetters.Except(customerLetters));

            Title("Set 5: last three characters of every customer and product name (with duplicates)");
            Print(customers.Select(c => LastThree(c.CustomerName))
                           .Concat(products.Select(p => LastThree(p.ProductName))));
            #endregion

            #region LINQ - Partitioning Operators
            Console.WriteLine("\n================ LINQ - Partitioning Operators ================");

            var washingtonOrders = customers.Where(c => c.Region == "WA").SelectMany(c => c.Orders);

            Title("Partitioning 1: first 3 orders from customers in Washington");
            Print(washingtonOrders.Take(3));

            Title("Partitioning 2: all but the first 2 orders from customers in Washington");
            Print(washingtonOrders.Skip(2));

            Title("Partitioning 3: elements until a number is less than its position");
            Print(arr.TakeWhile((n, index) => n >= index));

            Title("Partitioning 4: elements starting from the first one divisible by 3");
            Print(arr.SkipWhile(n => n % 3 != 0));

            Title("Partitioning 5: elements starting from the first one less than its position");
            Print(arr.SkipWhile((n, index) => n >= index));
            #endregion

            #region LINQ - Quantifiers
            Console.WriteLine("\n================ LINQ - Quantifiers ================");

            Title("Quantifiers 1: any word contains 'ei'?");
            Console.WriteLine(words.Any(w => w.Contains("ei")));

            Title("Quantifiers 2: categories that have at least one product out of stock");
            var someOutOfStock = products.GroupBy(p => p.Category)
                                         .Where(g => g.Any(p => p.UnitsInStock == 0));
            foreach (var g in someOutOfStock)
            {
                Console.WriteLine($"Category: {g.Key}");
                foreach (Product p in g)
                    Console.WriteLine($"   {p}");
            }

            Title("Quantifiers 3: categories where all products are in stock");
            var allInStock = products.GroupBy(p => p.Category)
                                     .Where(g => g.All(p => p.UnitsInStock > 0));
            foreach (var g in allInStock)
            {
                Console.WriteLine($"Category: {g.Key}");
                foreach (Product p in g)
                    Console.WriteLine($"   {p}");
            }
            #endregion

            #region LINQ - Grouping Operators
            Console.WriteLine("\n================ LINQ - Grouping Operators ================");

            Title("Grouping 1: numbers grouped by remainder when divided by 5");
            List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var byRemainder = numbers.GroupBy(n => n % 5);
            foreach (var g in byRemainder)
            {
                Console.WriteLine($"Numbers with a remainder of {g.Key} when divided by 5:");
                foreach (int n in g)
                    Console.WriteLine(n);
            }

            Title("Grouping 2: words grouped by first letter (dictionary_english.txt)");
            var byFirstLetter = words.Where(w => w.Length > 0)
                                     .GroupBy(w => w[0])
                                     .OrderBy(g => g.Key);
            foreach (var g in byFirstLetter)
                Console.WriteLine($"Letter '{g.Key}': {g.Count()} words (e.g. {string.Join(", ", g.Take(3))})");

            Title("Grouping 3: group words made of the same characters together (custom comparer)");
            string[] anagrams = { "from", "salt", "earn", " last", "near", "form" };
            var anagramGroups = anagrams.GroupBy(w => w, new AnagramEqualityComparer());
            foreach (var g in anagramGroups)
            {
                foreach (string w in g)
                    Console.WriteLine(w);
                Console.WriteLine("....");
            }
            #endregion
        }
    }
}