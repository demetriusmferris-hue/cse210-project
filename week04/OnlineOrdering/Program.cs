using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Island Palm Office Supply!");
        Address address1 = new Address("123 Palm Grove Road", "Lahaina", "Hawaii", "USA");
        Customer customer1 = new Customer("Leilani Koa", address1);
        List<Product> products1 = new List<Product>
        {
            new Product("Palm Notebook", "PN-104", 8.50m, 3),
            new Product("Tropical Pencil Pouch", "TP-208", 12.25m, 2)
        };
        Order order1 = new Order(customer1, products1);

        Address address2 = new Address("45 Coconut Tiki Lane", "Honolulu", "Hawaii", "USA");
        Customer customer2 = new Customer("Kai Santos", address2);
        List<Product> products2 = new List<Product>
        {
            new Product("Hibiscus Sticky Notes", "HS-315", 4.20m, 4),
            new Product("Bamboo Desk Organizer", "BO-420", 22.00m, 2),
            new Product("Ocean Blue Planner", "OP-522", 16.50m, 1)
        };
        Order order2 = new Order(customer2, products2);

        List<Order> orders = new List<Order> { order1, order2 };

        foreach (Order order in orders)
        {
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Island order total: ${order.GetTotalCost():F2}");
            Console.WriteLine();
        }
    }
}