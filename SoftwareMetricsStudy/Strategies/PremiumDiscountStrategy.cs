using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Strategies
{
    public class PremiumDiscountStrategy : ICustomerDiscountStrategy
    {
        public decimal GetDiscount(decimal subtotal)
        {
            return subtotal >= 1000 ? 0.15m : 0.10m;
        }
    }
}
