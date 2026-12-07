using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Strategies
{
    public class BusinessDiscountStrategy : ICustomerDiscountStrategy
    {
        public decimal GetDiscount(decimal subtotal)
        {
            return subtotal >= 1000 ? 0.20m : 0.15m;
        }
    }
}
