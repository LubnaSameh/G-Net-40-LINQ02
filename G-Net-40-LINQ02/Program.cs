using System;
using System.Collections.Generic;
using System.Linq;

namespace G_Net_40_LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1. Get top 3 most expensive products
            Console.WriteLine("--- 1. Top 3 Most Expensive Products ---");
            var top3Expensive = ListGenerator.ProductList
                .OrderByDescending(p => p.UnitPrice)
                .Take(3);

            foreach (var p in top3Expensive) Console.WriteLine($"{p.ProductName}: ${p.UnitPrice}");
            #endregion

            #region 2. Show page 2 of products, with page size = 5
            Console.WriteLine("\n--- 2. Page 2 of Products (Size = 5) ---");
            // Skip the first page (5 items) and Take the next 5
            var page2 = ListGenerator.ProductList.Skip(5).Take(5);

            foreach (var p in page2) Console.WriteLine($"{p.ProductName}");
            #endregion

            #region 3. Take products while UnitPrice < $25
            Console.WriteLine("\n--- 3. Products < $25 (Ordered by Price) ---");
            var cheapProducts = ListGenerator.ProductList
                .OrderBy(p => p.UnitPrice)
                .TakeWhile(p => p.UnitPrice < 25);

            foreach (var p in cheapProducts) Console.WriteLine($"{p.ProductName}: ${p.UnitPrice}");
            #endregion

            #region 4. Check if ALL products in "Seafood" are in stock
            Console.WriteLine("\n--- 4. Are all Seafood in stock? ---");
            var allSeafoodInStock = ListGenerator.ProductList
                .Where(p => p.Category == "Seafood")
                .All(p => p.UnitsInStock > 0);

            Console.WriteLine($"Result: {allSeafoodInStock}");
            #endregion

            #region 5. Check if the ID list contains 9
            Console.WriteLine("\n--- 5. Does list contain 9? ---");
            int[] ids = { 3, 9, 13, 18 };
            bool contains9 = ids.Contains(9);

            Console.WriteLine($"Result: {contains9}");
            #endregion

            #region 6. Group all products by Category with count
            Console.WriteLine("\n--- 6. Categories and Product Count ---");
            var categoryCounts = ListGenerator.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() });

            foreach (var g in categoryCounts) Console.WriteLine($"[{g.Category}] has {g.Count} products");
            #endregion

            #region 7. Group products by Category and project only names
            Console.WriteLine("\n--- 7. Category Groups (Names Only) ---");
            var groupedNames = ListGenerator.ProductList.GroupBy(p => p.Category);

            foreach (var group in groupedNames)
            {
                Console.WriteLine($"\nCategory: {group.Key}");
                foreach (var p in group) Console.WriteLine($"- {p.ProductName}");
            }
            #endregion

            #region 8. Categories that have MORE THAN 3 products
            Console.WriteLine("\n--- 8. Categories with > 3 products ---");
            var categoriesOver3 = ListGenerator.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Count() > 3);

            foreach (var g in categoriesOver3) Console.WriteLine($"Category: {g.Key} ({g.Count()} products)");
            #endregion

            #region 9. Group customers by Country (Query Syntax)
            Console.WriteLine("\n--- 9. Customers by Country ---");

            var customerStats = from c in ListGenerator.CustomerList
                                group c by c.Country into g
                                select new
                                {
                                    Country = g.Key,
                                    Count = g.Count(),
                                    TotalOrderValue = g.SelectMany(c => c.Orders).Sum(o => o.Total)
                                };
            foreach (var stat in customerStats)
                Console.WriteLine($"{stat.Country}: {stat.Count} Customers, Total Orders Value: ${stat.TotalOrderValue}");

            #endregion

            #region 10. Total number of units in stock
            Console.WriteLine("\n--- 10. Total Units In Stock ---");
            var totalStock = ListGenerator.ProductList.Sum(p => p.UnitsInStock);

            Console.WriteLine($"Total Stock Across All Products: {totalStock}");
            #endregion

            #region 11. CHEAPEST and MOST EXPENSIVE product prices
            Console.WriteLine("\n--- 11. Cheapest and Most Expensive Prices ---");
            var cheapest = ListGenerator.ProductList.Min(p => p.UnitPrice);
            var mostExpensive = ListGenerator.ProductList.Max(p => p.UnitPrice);

            Console.WriteLine($"Cheapest: ${cheapest} | Most Expensive: ${mostExpensive}");
            #endregion

            #region 12. Distinct list of all product categories
            Console.WriteLine("\n--- 12. Distinct Categories ---");
            var distinctCategories = ListGenerator.ProductList.Select(p => p.Category).Distinct();

            foreach (var c in distinctCategories) Console.WriteLine(c);
            #endregion

            #region 13. Product IDs in setA but NOT in setB
            Console.WriteLine("\n--- 13. setA EXCEPT setB ---");
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var uniqueToA = setA.Except(setB);
            Console.WriteLine(string.Join(", ", uniqueToA));
            #endregion

            #region 14. Countries in list1 but NOT in list2 (case-insensitive)
            Console.WriteLine("\n--- 14. Case-Insensitive Except ---");
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var uniqueCountries = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine(string.Join(", ", uniqueCountries));
            #endregion

            #region 15. Dictionary keyed by ProductID, retrieve ID=18
            Console.WriteLine("\n--- 15. Dictionary Lookup ---");
            // Converting the list to a Dictionary using Id as the Key
            var productDict = ListGenerator.ProductList.ToDictionary(p => p.Id);

            if (productDict.ContainsKey(18))
            {
                var p18 = productDict[18];
                Console.WriteLine($"Found: {p18.ProductName} at ${p18.UnitPrice}");
            }
            else
            {
                Console.WriteLine("Product ID 18 not found in the current mock data.");
            }
            #endregion

            #region 16. First product with price > $50
            Console.WriteLine("\n--- 16. First product > $50 ---");
            var firstOver50 = ListGenerator.ProductList.First(p => p.UnitPrice > 50);

            Console.WriteLine($"Product: {firstOver50.ProductName} (${firstOver50.UnitPrice})");
            #endregion

            #region 17. FirstOrDefault product with price > $500
            Console.WriteLine("\n--- 17. FirstOrDefault product > $500 ---");
            var firstOver500 = ListGenerator.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            if (firstOver500 != null)
                Console.WriteLine($"Product: {firstOver500.ProductName}");
            else
                Console.WriteLine("No product found > $500 (Returned Null)");
            #endregion

            #region 18. Multiplication table row for 7
            Console.WriteLine("\n--- 18. Multiplication Table for 7 ---");
            // Generates numbers from 1 to 12
            var tableOf7 = Enumerable.Range(1, 12).Select(i => $"{i} x 7 = {i * 7}");

            foreach (var row in tableOf7) Console.WriteLine(row);
            #endregion

            #region 19. Even numbers between 1 and 30
            Console.WriteLine("\n--- 19. Even numbers (1-30) ---");
            var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

            Console.WriteLine(string.Join(", ", evens));
            #endregion

            #region 20. Concatenate first 3 products with first 3 customers
            Console.WriteLine("\n--- 20. Concat Products and Customers ---");
            var top3Products = ListGenerator.ProductList.Select(p => p.ProductName).Take(3);
            var top3Customers = ListGenerator.CustomerList.Select(c => c.CustomerName).Take(3);

            var concatenated = top3Products.Concat(top3Customers);

            foreach (var item in concatenated) Console.WriteLine(item);
            #endregion

            #region 21. Pair each product with a customer (Zip)
            Console.WriteLine("\n--- 21. Zip Products with Customers ---");
            var paired = ListGenerator.ProductList.Zip(ListGenerator.CustomerList,
                (p, c) => $"{p.ProductName} sold to {c.CustomerName}");

            foreach (var pair in paired) Console.WriteLine(pair);
            #endregion
        }
    }
}