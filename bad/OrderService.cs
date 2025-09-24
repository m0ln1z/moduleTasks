using System;
using System.Linq;

namespace BadVersion
{
    // Нарушения: SRP (всё в одном классе), OCP (if/else для скидок и оплаты), DIP (жёсткая зависимость от FileLogger)
    public class OrderService
    {
        private readonly FileLogger logger = new FileLogger(); // DIP violation

        public void ProcessOrder(Order order)
        {
            if (!Validate(order))
            {
                logger.Log($"Order {order.Id} is invalid");
                Console.WriteLine("Order is invalid");
                return;
            }

            decimal total = CalculateTotal(order);
            decimal discounted = ApplyDiscount(order.DiscountCode, total); // OCP violation
            bool paid = Pay(order.PaymentType, discounted); // OCP violation

            PrintReport(order, total, discounted, paid); // SRP violation
        }

        private bool Validate(Order order)
        {
            return order.Items.Any() && order.Items.All(i => i.Quantity > 0);
        }

        private decimal CalculateTotal(Order order)
        {
            return order.Items.Sum(i => i.Product.Price * i.Quantity);
        }

        private decimal ApplyDiscount(string code, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(code)) return amount;
            if (code == "WELCOME10") return amount * 0.9m;
            if (code == "VIP20") return amount * 0.8m;
            return amount;
        }

        private bool Pay(PaymentType type, decimal amount)
        {
            if (type == PaymentType.Cash)
            {
                logger.Log($"Paid cash: {amount}");
                return true;
            }
            else if (type == PaymentType.Card)
            {
                logger.Log($"Paid by card: {amount}");
                return true;
            }
            else if (type == PaymentType.Crypto)
            {
                logger.Log($"Paid with crypto: {amount}");
                return true;
            }
            else
            {
                return false;
            }
        }

        private void PrintReport(Order order, decimal total, decimal discounted, bool paid)
        {
            Console.WriteLine($"Order #{order.Id}");
            foreach (var item in order.Items)
            {
                Console.WriteLine($"- {item.Product.Name} x{item.Quantity} = {item.Product.Price * item.Quantity:C}");
            }
            Console.WriteLine($"Total: {total:C}");
            Console.WriteLine($"After discount: {discounted:C}");
            Console.WriteLine($"Payment: {order.PaymentType}, Success: {paid}");
        }
    }

    public class FileLogger // DIP violation
    {
        public void Log(string message)
        {
            Console.WriteLine($"[FILE] {DateTime.Now:u} {message}");
        }
    }
}


