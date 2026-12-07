using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy
{

    public class OrderService
    {
        public decimal CalculateTotal(Order order)
        {
            ValidateOrder(order);

            decimal total = ApplyCustomerDiscount(order);
            total = ApplyDiscountCode(order, total);

            return total + CalculateShipping(order);
        }

        private void ValidateOrder(Order order)
        {
            if (order.Subtotal < 0)
            {
                throw new ArgumentException("Invalid subtotal");
            }

            if (order.ItemCount < 1)
            {
                throw new ArgumentException("Invalid item count");
            }
        }

        private decimal ApplyCustomerDiscount(Order order)
        {
            decimal discount = 0;

            if (order.Customer.CustomerType == "Regular"
                && order.Subtotal >= 1000)
            {
                discount = 0.05m;
            }
            else if (order.Customer.CustomerType == "Premium")
            {
                discount = order.Subtotal >= 1000
                    ? 0.15m : 0.10m;
            }
            else if (order.Customer.CustomerType == "Business")
            {
                discount = order.Subtotal >= 1000
                    ? 0.20m : 0.15m;
            }

            return order.Subtotal - order.Subtotal * discount;
        }

        private decimal ApplyDiscountCode(Order order, decimal total)
        {
            if (order.DiscountCode == "SAVE10")
            {
                total -= total * 0.10m;
            }
            else if (order.DiscountCode == "BULK5"
                     && order.ItemCount >= 10)
            {
                total -= total * 0.05m;
            }

            return total;
        }

        private decimal CalculateShipping(Order order)
        {
            if (order.Subtotal >= 1500
                && !order.ExpressShipping)
            {
                return 0;
            }

            if (order.Customer.Country == "Denmark")
            {
                return order.ExpressShipping ? 79 : 39;
            }
            else if (order.Customer.Country == "Sweden")
            {
                return order.ExpressShipping ? 119 : 69;
            }
            else
            {
                return order.ExpressShipping ? 179 : 99;
            }
        }
    }
}