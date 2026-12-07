using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Services
{
    public class ShippingService
    {
        public decimal CalculateShipping(Order order)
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
