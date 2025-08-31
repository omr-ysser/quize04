using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqPractice
{
    class Program
    {
        // Question 01: Generic Swap
        #region question 01
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion
        static void Main()
        {
            #region question 01 
            int x = 10, y = 20;
            Console.WriteLine($"Before swap ints: x={x}, y={y}");
            Swap(ref x, ref y);
            Console.WriteLine($"After  swap ints: x={x}, y={y}\n");

            string s1 = "hello", s2 = "world";
            Console.WriteLine($"Before swap strings: s1={s1}, s2={s2}");
            Swap(ref s1, ref s2);
            Console.WriteLine($"After  swap strings: s1={s1}, s2={s2}\n");
            #endregion
            #region Data Setup
            var products = new List<Product>
            {
                new() { Id=1,  Name="Chai",                 Category="Beverages", UnitPrice=18m, UnitsInStock=39 },
                new() { Id=2,  Name="Chang",               Category="Beverages", UnitPrice=19m, UnitsInStock=17 },
                new() { Id=3,  Name="Aniseed Syrup",       Category="Condiments",UnitPrice=10m, UnitsInStock=13 },
                new() { Id=4,  Name="Chef Anton's Cajun",  Category="Condiments",UnitPrice=22m, UnitsInStock=0  },
                new() { Id=5,  Name="Grandma's Boysen.",   Category="Condiments",UnitPrice=25m, UnitsInStock=120},
                new() { Id=6,  Name="Ikura",               Category="Seafood",   UnitPrice=31m, UnitsInStock=31 },
                new() { Id=7,  Name="Konbu",               Category="Seafood",   UnitPrice=6m,  UnitsInStock=24 },
                new() { Id=8,  Name="Carnarvon Tigers",    Category="Seafood",   UnitPrice=62.5m,UnitsInStock=42},
                new() { Id=9,  Name="Côte de Blaye",       Category="Beverages", UnitPrice=263.5m,UnitsInStock=0},
                new() { Id=10, Name="Chef Anton's Gumbo",  Category="Condiments",UnitPrice=21.35m,UnitsInStock=0},
                new() { Id=11, Name="Crab Meat",           Category="Seafood",   UnitPrice=56m, UnitsInStock=0  },
                new() { Id=12, Name="Caviar",              Category="Seafood",   UnitPrice=75m, UnitsInStock=5  },
            };

            var customers = new List<Customer>
            {
                new() { Id=1, Name="Alfreds Futterkiste" },
                new() { Id=2, Name="Bon app" },
                new() { Id=3, Name="Centro comercial Moctezuma" },
                new() { Id=4, Name="Consolidated Holdings" },
            };

            var orders = new List<Order>
            {
                new() { Id=100, CustomerId=1, Total=120m },
                new() { Id=101, CustomerId=1, Total=450m },
                new() { Id=102, CustomerId=2, Total=980m },
                new() { Id=103, CustomerId=2, Total=40m  },
                new() { Id=104, CustomerId=3, Total=305m },
                new() { Id=105, CustomerId=3, Total=50m  },
                new() { Id=106, CustomerId=3, Total=20m  },
                new() { Id=200, CustomerId=4, Total=15m  },
                new() { Id=201, CustomerId=4, Total=18m  },
                new() { Id=202, CustomerId=4, Total=21m  },
                new() { Id=203, CustomerId=4, Total=13m  },
                new() { Id=204, CustomerId=4, Total=19m  },
                new() { Id=205, CustomerId=4, Total=14m  },
                new() { Id=206, CustomerId=4, Total=50m  },
                new() { Id=207, CustomerId=4, Total=33m  },
                new() { Id=208, CustomerId=4, Total=27m  },
                new() { Id=209, CustomerId=4, Total=60m  },
                new() { Id=210, CustomerId=4, Total=45m  },
            };
            #endregion
            #region Linq Queries
            var avgPriceByCategory =
                products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, AveragePrice = g.Average(p => p.UnitPrice) })
                .OrderByDescending(x => x.AveragePrice);

            Console.WriteLine("Average unit price per category (desc):");
            foreach (var item in avgPriceByCategory)
                Console.WriteLine($"- {item.Category}: {item.AveragePrice:F2}");
            Console.WriteLine();


            var top5Seafood =
                products
                .Where(p => p.Category == "Seafood")
                .OrderByDescending(p => p.UnitPrice)
                .Take(5)
                .Select(p => new { p.Name, p.UnitPrice });

            Console.WriteLine("Top 5 most expensive Seafood products:");
            foreach (var p in top5Seafood)
                Console.WriteLine($"- {p.Name}: {p.UnitPrice}");
            Console.WriteLine();

           
            

           
            var outOfStockProductNames =
                products
                .Where(p => p.UnitsInStock == 0)
                .OrderBy(p => p.Name)
                .Select(p => p.Name);

            Console.WriteLine("Out of stock products (A-Z):");
            foreach (var name in outOfStockProductNames)
                Console.WriteLine($"- {name}");
            Console.WriteLine();

            var spendByCustomer =
          customers
          .Select(c => new
          {
              CustomerName = c.Name,
              TotalSpent = orders
                              .Where(o => o.CustomerId == c.Id) 
                              .Sum(o => o.Total)
          })
          .OrderByDescending(x => x.TotalSpent);

            Console.WriteLine("Customers by total spent (desc):");
            foreach (var c in spendByCustomer)
                Console.WriteLine($"- {c.CustomerName}: {c.TotalSpent}");


            var condiments =
                products
                .Where(p => p.Category == "Condiments");

            Console.WriteLine("Products in category 'Condiments':");
            foreach (var p in condiments)
                Console.WriteLine($"- {p.Name} ({p.UnitPrice})");
            Console.WriteLine();

           

        
            var customersWithBigOrder =
                customers
                .Where(c => orders.Any(o => o.CustomerId == c.Id && o.Total > 300))
                .Select(c => c.Name);

            Console.WriteLine("Customers with at least one order > $300:");
            foreach (var name in customersWithBigOrder)
                Console.WriteLine($"- {name}");
            #endregion
        }
    }


    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Category { get; set; } 
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public decimal Total { get; set; }
    }
}

