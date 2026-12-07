using SoftwareMetricsStudy.Strategies;
using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareMetricsStudy.Services
{
    public class CustomerDiscountService
    {
        private readonly Dictionary<string, ICustomerDiscountStrategy>
            _strategies = new()
            {
            { "Regular", new RegularDiscountStrategy() },
            { "Premium", new PremiumDiscountStrategy() },
            { "Business", new BusinessDiscountStrategy() }
            };

        private readonly ICustomerDiscountStrategy
            _defaultStrategy = new DefaultDiscountStrategy();

        public decimal ApplyDiscount(Order order)
        {
            ICustomerDiscountStrategy strategy = _defaultStrategy;

            if (order.Customer.CustomerType != null &&
                _strategies.TryGetValue(
                    order.Customer.CustomerType, out var selected))
            {
                strategy = selected;
            }

            decimal discount = strategy.GetDiscount(order.Subtotal);

            return order.Subtotal - order.Subtotal * discount;
        }
    }
}
