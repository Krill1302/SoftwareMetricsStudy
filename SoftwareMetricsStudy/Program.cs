using SoftwareMetricsStudy;

namespace SoftwareMetricsStudy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer
            {
                Name = "Christian",
                CustomerType = "Premium",
                Country = "Denmark"
            };

            Order order = new Order
            {
                Customer = customer,
                Subtotal = 1200,
                ItemCount = 5,
                ExpressShipping = false,
                DiscountCode = "SAVE10"
            };

            OrderService orderService = new OrderService();

            decimal total = orderService.CalculateTotal(order);
            Console.WriteLine($"Order total: {total:F2} DKK");
        }
    }
}
