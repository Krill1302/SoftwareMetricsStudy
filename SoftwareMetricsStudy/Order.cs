using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy
{
    public class Order
    {
        public Customer Customer { get; set; } = new();
        public decimal Subtotal { get; set; }
        public int ItemCount { get; set; }
        public bool ExpressShipping { get; set; }
        public string DiscountCode { get; set; } = "";
    }
}
