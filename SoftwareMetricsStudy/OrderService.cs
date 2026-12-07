using SoftwareMetricsStudy.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy
{

    public class OrderService
    {
        private readonly OrderValidator _validator = new();
        private readonly CustomerDiscountService _customerDiscount = new();
        private readonly DiscountCodeService _discountCode = new();
        private readonly ShippingService _shipping = new();

        public decimal CalculateTotal(Order order)
        {
            _validator.Validate(order);

            decimal total = _customerDiscount.ApplyDiscount(order);
            total = _discountCode.ApplyDiscount(order, total);

            return total + _shipping.CalculateShipping(order);
        }
    }
}