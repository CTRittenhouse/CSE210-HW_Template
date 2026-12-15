// Foundation 2 - Online Ordering
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        // Idaho order
        Address idaho = new Address("125 Shop Lane", "Rexburg", "Idaho", "USA");
        Customer sam = new Customer("Sam Miller", idaho);
        Order firstOrder = new Order(sam);
        firstOrder.AddProduct(new Product("Oil Filter", "OF12", 8, 2));
        firstOrder.AddProduct(new Product("Spark Plug", "SP34", 4, 6));
        orders.Add(firstOrder);

        // Canadian order
        Address alberta = new Address("42 Garage Road", "Calgary", "Alberta", "Canada");
        Customer amy = new Customer("Amy Wilson", alberta);
        Order secondOrder = new Order(amy);
        secondOrder.AddProduct(new Product("Wire Stripper", "WS10", 18, 1));
        secondOrder.AddProduct(new Product("Electrical Tape", "ET22", 3, 4));
        secondOrder.AddProduct(new Product("Fuse Kit", "FK15", 12, 2));
        orders.Add(secondOrder);

        // Display each order
        foreach (Order order in orders)
        {
            Console.WriteLine("Packing Label");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine("Shipping Label");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total with shipping: ${order.GetTotalPrice()}");
            Console.WriteLine();
        }
    }
}
