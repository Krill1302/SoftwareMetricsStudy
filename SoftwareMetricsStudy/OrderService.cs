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
            if (order.Customer.CustomerType == "Regular")
            {
                if (order.Subtotal >= 1000)
                {
                    discount = 0.05m;
                }
            }
            // Premium customer discount
            else if (order.Customer.CustomerType == "Premium")
            {
                if (order.Subtotal >= 1000)
                {
                    discount = 0.15m;
                }
                else
                {
                    discount = 0.10m;
                }
            }
            else if (order.Customer.CustomerType == "Business")
            {
                if (order.Subtotal >= 1000)
                {
                    discount = 0.20m;
                }
                else
                {
                    discount = 0.15m;
                }
            }

            total -= total * discount;

            // Discount codes
            if (order.DiscountCode == "SAVE10")
            {
                total -= total * 0.10m;
            }
            else if (order.DiscountCode == "BULK5")
            {
                if (order.ItemCount >= 10)
                {
                    total -= total * 0.05m;
                }
            }

            // Shipping
            if (order.Customer.Country == "Denmark")
            {
                if (order.ExpressShipping)
                {
                    shipping = 79;
                }
                else
                {
                    shipping = 39;
                }
            }
            else if (order.Customer.Country == "Sweden")
            {
                if (order.ExpressShipping)
                {
                    shipping = 119;
                }
                else
                {
                    shipping = 69;
                }
            }
            else
            {
                if (order.ExpressShipping)
                {
                    shipping = 179;
                }
                else
                {
                    shipping = 99;
                }
            }

            // Free standard shipping
            if (order.Subtotal >= 1500)
            {
                if (!order.ExpressShipping)
                {
                    shipping = 0;
                }
            }

            total += shipping;

            return total;
        }
    }
}
