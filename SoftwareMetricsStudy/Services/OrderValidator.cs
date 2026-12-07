using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Services
{
    public class OrderValidator
    {
        public void Validate(Order order)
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
    }
}
