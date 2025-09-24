using System.Collections.Generic;

namespace BadVersion
{
    public class Order
    {
        public int Id { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public string DiscountCode { get; set; } = string.Empty;
        public PaymentType PaymentType { get; set; }
    }

    public class OrderItem
    {
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }
    }

    public enum PaymentType
    {
        Cash,
        Card,
        Crypto
    }
}


