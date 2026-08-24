using ConsoleApp15;
using System;
using System.Collections.Generic;
using System.Linq;

// =========================================
// Product List
// =========================================

List<Product> ProductList = new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
                new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
                new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
                new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22, UnitsInStock = 53 },
                new Product { ProductID = 5, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25, UnitsInStock = 120 },
                new Product { ProductID = 6, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 31 },
                new Product { ProductID = 7, ProductName = "Queso Cabrales", Category = "Dairy Products", UnitPrice = 21, UnitsInStock = 22 },
                new Product { ProductID = 8, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 24 },
                new Product { ProductID = 9, ProductName = "Tofu", Category = "Produce", UnitPrice = 23.25m, UnitsInStock = 35 },
                new Product { ProductID = 10, ProductName = "Pavlova", Category = "Confections", UnitPrice = 17.45m, UnitsInStock = 29 }
            };


// =========================================
// Order List
// =========================================

List<Order> OrderList = new List<Order>
            {
                new Order
                {
                    OrderID = 1,
                    CustomerID = "ALFKI",
                    OrderDate = new DateTime(1996, 7, 4)
                },

                new Order
                {
                    OrderID = 2,
                    CustomerID = "ANATR",
                    OrderDate = new DateTime(1997, 1, 15)
                },

                new Order
                {
                    OrderID = 3,
                    CustomerID = "ANTON",
                    OrderDate = new DateTime(1997, 5, 20)
                },

                new Order
                {
                    OrderID = 4,
                    CustomerID = "BERGS",
                    OrderDate = new DateTime(1998, 3, 10)
                }
            };


// =========================================
// 1
// Seafood products
// =========================================

var q1 = ProductList
    .Where(p => p.Category == "Seafood");

foreach (var product in q1)
{
    Console.WriteLine(
        $"{product.ProductName} - {product.UnitPrice}"
    );
}


// =========================================
// 2
// Only product names
// =========================================

var q2 = ProductList
    .Select(p => p.ProductName);

foreach (var name in q2)
{
    Console.WriteLine(name);
}


// =========================================
// 3
// Sort by UnitPrice ascending
// =========================================

var q3 = ProductList
    .OrderBy(p => p.UnitPrice);

foreach (var product in q3)
{
    Console.WriteLine(
        $"{product.ProductName} - {product.UnitPrice}"
    );
}


// =========================================
// 4
// UnitPrice between 10 and 30
// =========================================

var q4 = ProductList
    .Where(p => p.UnitPrice >= 10 &&
                p.UnitPrice <= 30);

foreach (var product in q4)
{
    Console.WriteLine(
        $"{product.ProductName} - {product.UnitPrice}"
    );
}


// =========================================
// 5
// In Stock + Condiments
// =========================================

var q5 = ProductList
    .Where(p => p.UnitsInStock > 0 &&
                p.Category == "Condiments");

foreach (var product in q5)
{
    Console.WriteLine(product.ProductName);
}


// =========================================
// 6
// Anonymous Type
// =========================================

var q6 = ProductList
    .Select(p => new
    {
        Name = p.ProductName,
        Price = p.UnitPrice,
        StockStatus = p.UnitsInStock > 0
            ? "Available"
            : "Out of Stock"
    });

foreach (var product in q6)
{
    Console.WriteLine(
        $"{product.Name} - {product.Price} - {product.StockStatus}"
    );
}


// =========================================
// 7
// Position + Product Name
// =========================================

var q7 = ProductList
    .Select((p, index) => new
    {
        Position = index + 1,
        Name = p.ProductName
    });

foreach (var product in q7)
{
    Console.WriteLine(
        $"{product.Position}. {product.Name}"
    );
}


// =========================================
// 8
// Category ascending
// UnitPrice descending
// =========================================

var q8 = ProductList
    .OrderBy(p => p.Category)
    .ThenByDescending(p => p.UnitPrice);

foreach (var product in q8)
{
    Console.WriteLine(
        $"{product.Category} - {product.ProductName} - {product.UnitPrice}"
    );
}


// =========================================
// 9
// Beverages + stock descending
// =========================================

var q9 = ProductList
    .Where(p => p.Category == "Beverages")
    .OrderByDescending(p => p.UnitsInStock);

foreach (var product in q9)
{
    Console.WriteLine(
        $"{product.ProductName} - {product.UnitsInStock}"
    );
}


// =========================================
// 10
// Query Syntax
// Orders from 1997 or later
// =========================================

var q10 =
    from order in OrderList
    from year in new[] { order.OrderDate.Year }
    where year >= 1997
    select new
    {
        order.CustomerID,
        order.OrderDate
    };

foreach (var order in q10)
{
    Console.WriteLine(
        $"{order.CustomerID} - {order.OrderDate:d}"
    );
}


// =========================================
// 11
// Position alongside ProductName
// =========================================

var q11 = ProductList
    .Select((p, index) => new
    {
        Position = index + 1,
        ProductName = p.ProductName
    });

foreach (var product in q11)
{
    Console.WriteLine(
        $"{product.Position} - {product.ProductName}"
    );
}


// =========================================
// 12
// Sort by length
// Then case-insensitive
// =========================================

string[] Arr =
{
                "aPPLE",
                "AbaCus",
                "BrAnCh",
                "BlUeBeRrY",
                "ClOvEr",
                "cHeRrY"
            };

var q12 = Arr
    .OrderBy(word => word.Length)
    .ThenBy(
        word => word,
        StringComparer.OrdinalIgnoreCase
    );

foreach (var word in q12)
{
    Console.WriteLine(word);
}


// =========================================
// 13
// Second letter is 'i'
// Then reverse
// =========================================

var q13 = Arr
    .Where(word =>
        word.Length >= 2 &&
        char.ToLower(word[1]) == 'i')
    .Reverse();

foreach (var word in q13)
{
    Console.WriteLine(word);
}


Console.ReadKey();
       
