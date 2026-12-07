using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Strategies
{
    public class DefaultDiscountStrategy : ICustomerDiscountStrategy
    {
        public decimal GetDiscount(decimal subtotal)
        {
            return 0m;
        }
    }
}
