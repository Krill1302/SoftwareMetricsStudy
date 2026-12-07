using SoftwareMetricsStudy;
using Xunit;

namespace SoftwareMetricsStudy.Tests
{
    public class UnitTest1
    {
       
        public class OrderServiceTests
        {
            private readonly OrderService _service = new();

            [Theory]
            [InlineData("Regular", 500, 539)]
            [InlineData("Regular", 1000, 989)]
            [InlineData("Premium", 500, 489)]
            [InlineData("Premium", 1000, 889)]
            [InlineData("Business", 500, 464)]
            [InlineData("Business", 1000, 839)]
            public void CalculateTotal_CustomerDiscount(
                string customerType, int subtotal, int expected)
            {
                Order order = CreateOrder(subtotal, customerType);

                decimal result = _service.CalculateTotal(order);

                Assert.Equal((decimal)expected, result);
            }

            [Theory]
            [InlineData("Denmark", false, 539)]
            [InlineData("Denmark", true, 579)]
            [InlineData("Sweden", false, 569)]
            [InlineData("Sweden", true, 619)]
            [InlineData("Germany", false, 599)]
            [InlineData("Germany", true, 679)]
            public void CalculateTotal_Shipping(
                string country, bool express, int expected)
            {
                Order order = CreateOrder(500);
                order.Customer.Country = country;
                order.ExpressShipping = express;

                decimal result = _service.CalculateTotal(order);

                Assert.Equal((decimal)expected, result);
            }

            [Theory]
            [InlineData(1499, false, 1463.05)]
            [InlineData(1500, false, 1425)]
            [InlineData(1500, true, 1504)]
            public void CalculateTotal_FreeShipping(
                int subtotal, bool express, double expected)
            {
                Order order = CreateOrder(subtotal);
                order.ExpressShipping = express;

                decimal result = _service.CalculateTotal(order);

                Assert.Equal((decimal)expected, result);
            }

            [Theory]
            [InlineData("SAVE10", 5, 489)]
            [InlineData("BULK5", 10, 514)]
            [InlineData("BULK5", 9, 539)]
            [InlineData("INVALID", 5, 539)]
            public void CalculateTotal_DiscountCode(
                string code, int itemCount, int expected)
            {
                Order order = CreateOrder(500);
                order.DiscountCode = code;
                order.ItemCount = itemCount;

                decimal result = _service.CalculateTotal(order);

                Assert.Equal((decimal)expected, result);
            }

            [Theory]
            [InlineData(-100, 5)]
            [InlineData(500, 0)]
            [InlineData(500, -1)]
            public void CalculateTotal_InvalidOrder(
                int subtotal, int itemCount)
            {
                Order order = CreateOrder(subtotal);
                order.ItemCount = itemCount;

                Assert.Throws<ArgumentException>(
                    () => _service.CalculateTotal(order));
            }

            [Fact]
            public void CalculateTotal_CombinedDiscounts()
            {
                Order order = CreateOrder(1200, "Premium");
                order.DiscountCode = "SAVE10";

                decimal result = _service.CalculateTotal(order);

                Assert.Equal(957m, result);
            }

            private Order CreateOrder(
                decimal subtotal,
                string customerType = "Regular")
            {
                return new Order
                {
                    Customer = new Customer
                    {
                        Name = "Test Customer",
                        CustomerType = customerType,
                        Country = "Denmark"
                    },
                    Subtotal = subtotal,
                    ItemCount = 5,
                    ExpressShipping = false,
                    DiscountCode = ""
                };
            }
        }
    }
}
