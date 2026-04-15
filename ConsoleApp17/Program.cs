using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQ_Full_Task
{
    #region Classes
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = default!;
        public string Category { get; set; } = default!;
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Order
    {
        public decimal Total { get; set; }
    }

    public class Customer
    {
        public string CompanyName { get; set; } = default!;
        public string Country { get; set; } = default!;
        public List<Order> Orders { get; set; } = default!;
    }
    #endregion

    class Program
    {
        #region ProductList
        static List<Product> ProductList = new List<Product>
        {
            new Product{ ProductID=1, ProductName="Chai", Category="Beverages", UnitPrice=18, UnitsInStock=39},
            new Product{ ProductID=2, ProductName="Chang", Category="Beverages", UnitPrice=19, UnitsInStock=17},
            new Product{ ProductID=3, ProductName="Aniseed Syrup", Category="Condiments", UnitPrice=10, UnitsInStock=13},
            new Product{ ProductID=4, ProductName="Chef Anton", Category="Condiments", UnitPrice=22, UnitsInStock=53},
            new Product{ ProductID=5, ProductName="Ikura", Category="Seafood", UnitPrice=31, UnitsInStock=20},
            new Product{ ProductID=6, ProductName="Konbu", Category="Seafood", UnitPrice=6, UnitsInStock=0},
            new Product{ ProductID=7, ProductName="Caviar", Category="Seafood", UnitPrice=100, UnitsInStock=5},
            new Product{ ProductID=8, ProductName="Tofu", Category="Produce", UnitPrice=23, UnitsInStock=35},
            new Product{ ProductID=9, ProductName="Pavlova", Category="Desserts", UnitPrice=45, UnitsInStock=29},
            new Product{ ProductID=18, ProductName="Côte de Blaye", Category="Beverages", UnitPrice=263, UnitsInStock=17}
        };
        #endregion

        #region CustomerList
        static List<Customer> CustomerList = new List<Customer>
        {
            new Customer
            {
                CompanyName="Alfreds Futterkiste",
                Country="Germany",
                Orders = new List<Order>
                {
                    new Order{ Total = 1200 },
                    new Order{ Total = 300 }
                }
            },
            new Customer
            {
                CompanyName="Around the Horn",
                Country="UK",
                Orders = new List<Order>
                {
                    new Order{ Total = 500 },
                    new Order{ Total = 700 }
                }
            },
            new Customer
            {
                CompanyName="Bon app",
                Country="France",
                Orders = new List<Order>
                {
                    new Order{ Total = 900 }
                }
            },
            new Customer
            {
                CompanyName="Eastern Connection",
                Country="Germany",
                Orders = new List<Order>
                {
                    new Order{ Total = 400 }
                }
            }
        };
        #endregion

        static void Main()
        {

            #region 1 Top 3 most expensive
            var q1 = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            #endregion

            #region 2 Page 2 size 5
            var q2 = ProductList.Skip(5).Take(5);
            #endregion

            #region 3 Take while price < 25
            var q3 = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            #endregion

            #region 4 ALL seafood in stock?
            bool q4 = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            #endregion

            #region 5 Contains 9
            int[] ids = { 3, 9, 13, 18 };
            bool q5 = ids.Contains(9);
            #endregion

            #region 6 Group by category count
            var q6 = ProductList.GroupBy(p => p.Category)
                .Select(g => new { g.Key, Count = g.Count() });
            #endregion

            #region 7 Group names only
            var q7 = ProductList.GroupBy(p => p.Category)
                .Select(g => new { g.Key, Names = g.Select(p => p.ProductName) });
            #endregion

            #region 8 Categories > 3 products
            var q8 = ProductList.GroupBy(p => p.Category)
                .Where(g => g.Count() > 3)
                .Select(g => g.Key);
            #endregion

            #region 9 Query syntax customers by country
            var q9 =
                from c in CustomerList
                group c by c.Country into g
                select new
                {
                    Country = g.Key,
                    Count = g.Count(),
                    TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
                };
            #endregion

            #region 10 Total units in stock
            int q10 = ProductList.Sum(p => p.UnitsInStock);
            #endregion

            #region 11 Min & Max price
            decimal minPrice = ProductList.Min(p => p.UnitPrice);
            decimal maxPrice = ProductList.Max(p => p.UnitPrice);
            #endregion

            #region 12 Distinct categories
            var q12 = ProductList.Select(p => p.Category).Distinct();
            #endregion

            #region 13 setA not in setB
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var q13 = setA.Except(setB);
            #endregion

            #region 14 Countries not in list2 ignore case
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var q14 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            #endregion

            #region 15 Dictionary + get id 18
            var dict = ProductList.ToDictionary(p => p.ProductID);
            var product18 = dict[18];
            #endregion

            #region 16 First price > 50
            var q16 = ProductList.First(p => p.UnitPrice > 50);
            #endregion

            #region 17 FirstOrDefault > 500
            var q17 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            #endregion

            #region 18 Multiplication row of 7
            var q18 = Enumerable.Range(1, 10).Select(n => 7 * n);
            #endregion

            #region 19 Even numbers 1-30
            var q19 = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
            #endregion

            #region 20 Concat names
            var q20 = ProductList.Select(p => p.ProductName).Take(3)
                .Concat(CustomerList.Select(c => c.CompanyName).Take(3));
            #endregion

            #region 21 Zip product with customer
            var q21 = ProductList.Zip(CustomerList,
                (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
            #endregion

            Console.WriteLine("All Queries Created Successfully ✔");
        }
    }
}