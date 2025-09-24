using System.Collections.Generic;

namespace RefactoredVersion
{
    // SRP: разделяем модели и поведения
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public string DiscountCode { get; set; } = string.Empty;
    }

    public class OrderItem
    {
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }
    }

    // DIP: абстракции
    public interface ILogger
    {
        void Log(string message);
    }

    public interface IOrderValidator
    {
        bool IsValid(Order order);
    }

    public interface IDiscountStrategy
    {
        decimal Apply(decimal amount, string code);
    }

    public interface IPaymentStrategy
    {
        bool Pay(decimal amount);
        string Name { get; }
    }

    public interface IReportRenderer
    {
        void Render(Order order, decimal total, decimal discounted, string paymentName, bool success);
    }
}


