using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Strategies
{
    public class RegularDiscountStrategy : ICustomerDiscountStrategy
    {
        public decimal GetDiscount(decimal subtotal)
        {
            return subtotal >= 1000 ? 0.05m : 0m;
        }
    }
}
