using System.Linq;

namespace RefactoredVersion
{
    // Класс высокого уровня зависит от абстракций (DIP)
    public class OrderProcessor
    {
        private readonly ILogger logger;
        private readonly IOrderValidator validator;
        private readonly IDiscountStrategy discountStrategy;
        private readonly IPaymentStrategy paymentStrategy;
        private readonly IReportRenderer reportRenderer;

        public OrderProcessor(
            ILogger logger,
            IOrderValidator validator,
            IDiscountStrategy discountStrategy,
            IPaymentStrategy paymentStrategy,
            IReportRenderer reportRenderer)
        {
            this.logger = logger;
            this.validator = validator;
            this.discountStrategy = discountStrategy;
            this.paymentStrategy = paymentStrategy;
            this.reportRenderer = reportRenderer;
        }

        public void Process(Order order)
        {
            if (!validator.IsValid(order))
            {
                logger.Log($"Order {order.Id} is invalid");
                reportRenderer.Render(order, 0m, 0m, paymentStrategy.Name, false);
                return;
            }

            decimal total = order.Items.Sum(i => i.Product.Price * i.Quantity);
            decimal discounted = discountStrategy.Apply(total, order.DiscountCode);
            bool success = paymentStrategy.Pay(discounted);
            logger.Log($"Payment via {paymentStrategy.Name}: {(success ? "ok" : "failed")}");
            reportRenderer.Render(order, total, discounted, paymentStrategy.Name, success);
        }
    }
}


