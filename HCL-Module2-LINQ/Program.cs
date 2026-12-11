using System;
using System.Collections.Generic;
using System.Linq;

public class OrderItem
{
    public int Id { get; set; }
    public string ClientName { get; set; }
    public string ProductType { get; set; }
    public decimal Amount { get; set; }
    public bool Completed { get; set; }
}

class Program
{
    static void Main()
    {
        List<OrderItem> orderList = new List<OrderItem>
        {
            new OrderItem { Id = 101, ClientName = "Anbu", ProductType = "Electronics", Amount = 1200.00m, Completed = true },
            new OrderItem { Id = 102, ClientName = "Babu", ProductType = "Books", Amount = 45.50m, Completed = true },
            new OrderItem { Id = 103, ClientName = "Chitra", ProductType = "Clothing", Amount = 150.00m, Completed = false },
            new OrderItem { Id = 104, ClientName = "Riyaz", ProductType = "Electronics", Amount = 350.00m, Completed = true },
            new OrderItem { Id = 105, ClientName = "David", ProductType = "Electronics", Amount = 800.00m, Completed = false },
            new OrderItem { Id = 106, ClientName = "Bavani", ProductType = "Clothing", Amount = 90.00m, Completed = true }
        };

        var completedOrders = orderList.Where(item => item.Completed);
        Console.WriteLine("Delivered Orders:");
        completedOrders.ToList().ForEach(item => Console.WriteLine(item.Id + " " + item.ClientName));

        var largeOrders = orderList.Where(item => item.Amount > 500);
        Console.WriteLine("\nOrders Above 500:");
        largeOrders.ToList().ForEach(item => Console.WriteLine(item.ClientName + " " + item.Amount));

        var rankedOrders = orderList.OrderByDescending(item => item.Amount);
        Console.WriteLine("\nSorted Orders:");
        rankedOrders.ToList().ForEach(item => Console.WriteLine(item.ClientName + " " + item.Amount));

        decimal overallRevenue = orderList.Sum(item => item.Amount);
        Console.WriteLine("\nTotal Sales: " + overallRevenue);

        var categoryBuckets = orderList.GroupBy(item => item.ProductType);
        Console.WriteLine("\nOrders By Category:");
        categoryBuckets.ToList().ForEach(bucket => Console.WriteLine(bucket.Key + " = " + bucket.Count()));

        var topOrder = orderList.OrderByDescending(item => item.Amount).First();
        Console.WriteLine("\nHighest Order:");
        Console.WriteLine(topOrder.ClientName + " " + topOrder.Amount);

        decimal meanOrderValue = orderList.Average(item => item.Amount);
        Console.WriteLine("\nAverage Order Amount: " + meanOrderValue);
    }
}
