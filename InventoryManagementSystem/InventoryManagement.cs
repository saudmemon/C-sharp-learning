using System;
using System.Collections.Generic;

class Program
{
    static List<string> productNames = new List<string>();
    static List<double> productPrices = new List<double>();
    static List<int> productStocks = new List<int>();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n===== Inventory Management System =====");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Update Stock");
            Console.WriteLine("4. Remove Product");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;

                case "2":
                    ViewProducts();
                    break;

                case "3":
                    UpdateStock();
                    break;

                case "4":
                    RemoveProduct();
                    break;

                case "5":
                    Console.WriteLine("Thank you for using Inventory Management System.");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void AddProduct()
    {
        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Product Price: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Enter Stock Quantity: ");
        int stock = int.Parse(Console.ReadLine());

        productNames.Add(name);
        productPrices.Add(price);
        productStocks.Add(stock);

        Console.WriteLine("Product added successfully!");
    }

    static void ViewProducts()
    {
        if (productNames.Count == 0)
        {
            Console.WriteLine("No products available.");
            return;
        }

        Console.WriteLine("\n===== Product List =====");

        for (int i = 0; i < productNames.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {productNames[i]}");
            Console.WriteLine($"   Price: {productPrices[i]}");
            Console.WriteLine($"   Stock: {productStocks[i]}");
            Console.WriteLine();
        }
    }

    static void UpdateStock()
    {
        if (productNames.Count == 0)
        {
            Console.WriteLine("No products available.");
            return;
        }

        ViewProducts();

        Console.Write("Enter Product Number: ");
        int number = int.Parse(Console.ReadLine());

        if (number >= 1 && number <= productNames.Count)
        {
            Console.Write("Enter New Stock Quantity: ");
            int newStock = int.Parse(Console.ReadLine());

            productStocks[number - 1] = newStock;

            Console.WriteLine("Stock updated successfully!");
        }
        else
        {
            Console.WriteLine("Invalid product number.");
        }
    }

    static void RemoveProduct()
    {
        if (productNames.Count == 0)
        {
            Console.WriteLine("No products available.");
            return;
        }

        ViewProducts();

        Console.Write("Enter Product Number to Remove: ");
        int number = int.Parse(Console.ReadLine());

        if (number >= 1 && number <= productNames.Count)
        {
            productNames.RemoveAt(number - 1);
            productPrices.RemoveAt(number - 1);
            productStocks.RemoveAt(number - 1);

            Console.WriteLine("Product removed successfully!");
        }
        else
        {
            Console.WriteLine("Invalid product number.");
        }
    }
}