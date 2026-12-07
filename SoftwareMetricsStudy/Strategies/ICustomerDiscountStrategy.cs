using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Strategies
{
    public interface ICustomerDiscountStrategy
    {
        decimal GetDiscount(decimal subtotal);
    }
}
