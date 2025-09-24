using System;
using System.Collections.Generic;

namespace BadVersion
{
    class Program
    {
        static void Main(string[] args)
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Keyboard", Price = 50m },
                new Product { Id = 2, Name = "Mouse", Price = 25m },
                new Product { Id = 3, Name = "Monitor", Price = 200m }
            };

            var order = new Order
            {
                Id = 1001,
                Items = new List<OrderItem>
                {
                    new OrderItem { Product = products[0], Quantity = 1 },
                    new OrderItem { Product = products[1], Quantity = 2 },
                    new OrderItem { Product = products[2], Quantity = 1 }
                },
                DiscountCode = "WELCOME10",
                PaymentType = PaymentType.Card
            };

            var service = new OrderService();
            service.ProcessOrder(order);
        }
    }
}
