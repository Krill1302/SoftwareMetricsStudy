using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy
{

    public class OrderService
    {
        public decimal CalculateTotal(Order order)
        {
            if (order.Subtotal < 0)
            {
                throw new ArgumentException("Invalid subtotal");
            }

            if (order.ItemCount < 1)
            {
                throw new ArgumentException("Invalid item count");
            }

            decimal total = order.Subtotal;
            decimal discount = 0;
            decimal shipping = 0;

            // Customer discount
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

            total -= total * discount;

            // Discount codes
            if (order.DiscountCode == "SAVE10")
            {
                total -= total * 0.10m;
            }
            else if (order.DiscountCode == "BULK5"
                     && order.ItemCount >= 10)
            {
                total -= total * 0.05m;
            }

            // Free standard shipping
            if (order.Subtotal >= 1500
                && !order.ExpressShipping)
            {
                return total;
            }

            // Shipping
            if (order.Customer.Country == "Denmark")
            {
                shipping = order.ExpressShipping ? 79 : 39;
            }
            else if (order.Customer.Country == "Sweden")
            {
                shipping = order.ExpressShipping ? 119 : 69;
            }
            else
            {
                shipping = order.ExpressShipping ? 179 : 99;
            }

            return total + shipping;
        }
    }
}