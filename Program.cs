using System;
using System.Linq;
using static LINQ.DataSources.Source; 

namespace LinqAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q1
            Console.WriteLine("Q1 - Seafood");
            var seafood = ProductList.Where(p => p.Category == "Seafood");

            foreach (var product in seafood)
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice:F2}");

            // Q2
            Console.WriteLine("\nQ2 - Product names");
            var names = ProductList.Select(p => p.ProductName).ToList();

            foreach (var name in names)
                Console.WriteLine(name);

            // Q3
            Console.WriteLine("\nQ3 - Price ascending");
            var sortedProducts = ProductList.OrderBy(p => p.UnitPrice);

            foreach (var product in sortedProducts)
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice:F2}");

            // Q4
            Console.WriteLine("\nQ4 - Prices from 10 to 30");
            var productsInRange = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var product in productsInRange)
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice:F2}");

            // Q5
            Console.WriteLine("\nQ5 - Condiments in stock");
            var condiments = ProductList.Where(p => (p.Category == "Condiments" || p.Category == "Spices & Condiments")
                                                   && p.UnitsInStock > 0);

            foreach (var product in condiments)
                Console.WriteLine($"{product.ProductName} - {product.UnitsInStock}");

            // Q6
            Console.WriteLine("\nQ6 - Stock status");
            var productInfo = ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in productInfo)
                Console.WriteLine($"{item.Name} - {item.Price:F2} - {item.StockStatus}");

            // Q7
            Console.WriteLine("\nQ7 - Numbered products");
            var numberedNames = ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var name in numberedNames)
                Console.WriteLine(name);

            // Q8
            Console.WriteLine("\nQ8 - Category ascending, price descending");
            var byCategory = ProductList.OrderBy(p => p.Category)
                                        .ThenByDescending(p => p.UnitPrice);

            foreach (var product in byCategory)
                Console.WriteLine($"{product.Category} - {product.ProductName} - {product.UnitPrice:F2}");

            // Q9
            Console.WriteLine("\nQ9 - Beverages by stock");
            var beverages = ProductList.Where(p => p.Category == "Beverages")
                                       .OrderByDescending(p => p.UnitsInStock);

            foreach (var product in beverages)
                Console.WriteLine($"{product.ProductName} - {product.UnitsInStock}");

            // Q10 - Query syntax with a compound from clause
            Console.WriteLine("\nQ10 - Orders from 1997 onwards");
            var orders = from customer in CustomerList
                         from order in customer.Orders
                         where order.OrderDate.Year >= 1997
                         select new { customer.CustomerID, order.OrderDate };

            foreach (var item in orders)
                Console.WriteLine($"{item.CustomerID} - {item.OrderDate:yyyy-MM-dd}");

            // Q11
            Console.WriteLine("\nQ11 - Position and product name");
            var positions = ProductList.Select((p, index) => new
            {
                Position = index + 1,
                p.ProductName
            });

            foreach (var item in positions)
                Console.WriteLine($"{item.Position} - {item.ProductName}");

            // Q12
            Console.WriteLine("\nQ12 - Word length, then alphabetical order");
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var words = Arr.OrderBy(word => word.Length)
                           .ThenBy(word => word, StringComparer.OrdinalIgnoreCase);

            foreach (var word in words)
                Console.WriteLine(word);

            // Q13
            Console.WriteLine("\nQ13 - Digits with i as the second letter in reverse order");
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var result = digits.Where(d => d[1] == 'i').Reverse().ToList();

            foreach (var digit in result)
                Console.WriteLine(digit);
        }
    }
}
