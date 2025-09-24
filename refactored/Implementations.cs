using System;
using System.Linq;

namespace RefactoredVersion
{
    // Логирование через интерфейс
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[LOG] {DateTime.Now:u} {message}");
        }
    }

    // Валидация отдельно
    public class OrderValidator : IOrderValidator
    {
        public bool IsValid(Order order)
        {
            return order.Items.Any() && order.Items.All(i => i.Quantity > 0);
        }
    }

    // Скидки как стратегия
    public class SimpleDiscountStrategy : IDiscountStrategy
    {
        public decimal Apply(decimal amount, string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return amount;
            return code switch
            {
                "WELCOME10" => amount * 0.9m,
                "VIP20" => amount * 0.8m,
                _ => amount
            };
        }
    }

    // Платежи как стратегия
    public class CashPayment : IPaymentStrategy
    {
        public string Name => "Cash";
        public bool Pay(decimal amount) => true;
    }

    public class CardPayment : IPaymentStrategy
    {
        public string Name => "Card";
        public bool Pay(decimal amount) => true;
    }

    public class CryptoPayment : IPaymentStrategy
    {
        public string Name => "Crypto";
        public bool Pay(decimal amount) => true;
    }

    // Отчёт отдельно
    public class ConsoleReportRenderer : IReportRenderer
    {
        public void Render(Order order, decimal total, decimal discounted, string paymentName, bool success)
        {
            Console.WriteLine($"Order #{order.Id}");
            foreach (var item in order.Items)
            {
                Console.WriteLine($"- {item.Product.Name} x{item.Quantity} = {item.Product.Price * item.Quantity:C}");
            }
            Console.WriteLine($"Total: {total:C}");
            Console.WriteLine($"After discount: {discounted:C}");
            Console.WriteLine($"Payment: {paymentName}, Success: {success}");
        }
    }
}


