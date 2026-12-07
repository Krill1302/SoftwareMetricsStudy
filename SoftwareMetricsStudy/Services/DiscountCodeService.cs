using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Services
{
    public class DiscountCodeService
    {
        public decimal ApplyDiscount(Order order, decimal total)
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
    }
}
