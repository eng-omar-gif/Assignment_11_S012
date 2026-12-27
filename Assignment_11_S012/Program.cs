
using System;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
}

public class Program
{
    // Starter Product Catalog
    static List<Product> catalog = new()
    {
        new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
        new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
        new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
        new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
        new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
        new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
        new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
        new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
        new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
        new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
    };

    // Task 01: Func<Product, bool>
    // Used because we need a condition that returns true or false.
    static List<Product> SearchProducts(List<Product> products,Func<Product, bool> filter)
    {
        List<Product> result = new();

        foreach (Product product in products)
        {
            if (filter(product))
            {
                result.Add(product);
            }
        }

        return result;
    }

    // Task 03.1: Action<Product>
    // Used because we want to perform an operation without returning a value.
    static void PrintReport(List<Product> products,Action<Product> printAction)
    {
        foreach (Product product in products)
        {
            printAction(product);
        }
    }

    // Task 03.2: Func<Product, string>
    // Used because we transform each Product into a String.
    static List<string> TransformProducts(List<Product> products,Func<Product, string> transform)
    {
        List<string> result = new();

        foreach (Product product in products)
        {
            result.Add(transform(product));
        }

        return result;
    }

    // Task 03.3: Predicate<Product>
    // Used because it checks a condition and returns true or false.
    static List<Product> FilterProducts(List<Product> products,Predicate<Product> condition)
    {
        List<Product> result = new();

        foreach (Product product in products)
        {
            if (condition(product))
            {
                result.Add(product);
            }
        }

        return result;
    }

    static void Main()
    {
       
        // Task 01: Smart Product Search

        Console.WriteLine("--- Electronics ---");

        List<Product> electronics = SearchProducts(
            catalog,
            p => p.Category == "Electronics"
        );

        foreach (Product p in electronics)
        {
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        }

        Console.WriteLine("\n--- Under $50 ---");

        List<Product> cheapProducts = SearchProducts(
            catalog,
            p => p.Price < 50
        );

        foreach (Product p in cheapProducts)
        {
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        }

        Console.WriteLine("\n--- In Stock ---");

        List<Product> availableProducts = SearchProducts(
            catalog,
            p => p.Stock > 0
        );

        foreach (Product p in availableProducts)
        {
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        }

        Console.WriteLine("\n--- Clothing Under $100 ---");

        List<Product> clothingProducts = SearchProducts(
            catalog,
            p => p.Category == "Clothing" && p.Price < 100
        );

        foreach (Product p in clothingProducts)
        {
            Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        }


       
        // Task 03.1: Print Reports

        Console.WriteLine("\n--- Short Report ---");

        PrintReport(catalog, p =>
        {
            Console.WriteLine($"{p.Name} - ${p.Price}");
        });

        Console.WriteLine("\n--- Detailed Report ---");

        PrintReport(catalog, p =>
        {
            Console.WriteLine(
                $"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"
            );
        });


        // Task 03.2: Transform Products
        
        Console.WriteLine("\n--- Summary List ---");

        List<string> summary = TransformProducts(
            catalog,
            p => $"{p.Name} (${p.Price})"
        );

        foreach (string item in summary)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\n--- Price Labels ---");

        List<string> priceLabels = TransformProducts(
            catalog,
            p => p.Price > 100 ? "Expensive!" : "Affordable"
        );

        for (int i = 0; i < catalog.Count; i++)
        {
            Console.WriteLine($"{catalog[i].Name}: {priceLabels[i]}");
        }

        // Task 03.3: Filter Products

        Console.WriteLine("\n--- Low-Stock Alert ---");

        List<Product> lowStockProducts = FilterProducts(
            catalog,
            p => p.Stock < 20
        );

        foreach (Product p in lowStockProducts)
        {
            Console.WriteLine(
                $"[LOW STOCK] {p.Name}: only {p.Stock} left!"
            );
        }
    }
}
