using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Orders.DataAccessLayer.Entities;

namespace Orders.DataAccessLayer.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>, IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            var (orders, _) = GenerateDeterministicData();
            builder.HasData(orders);
        }

        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            var (_, items) = GenerateDeterministicData();
            builder.HasData(items);
        }

        private (List<Order> orders, List<OrderItem> items) GenerateDeterministicData()
        {
            var orders = new List<Order>();
            var items = new List<OrderItem>();
            var rand = new Random(42); // Seed fisso per determinismo

            int orderCounter = 1;
            int itemCounter = 1;

            for (int i = 1; i <= 20; i++)
            {
                string customerId = i.ToString();
                int ordersPerCustomer = (i % 3) + 1;

                for (int j = 0; j < ordersPerCustomer; j++)
                {
                    string orderId = orderCounter.ToString();
                    decimal totalAmount = 0;
                    int itemsPerOrder = (orderCounter % 4) + 1;

                    for (int k = 0; k < itemsPerOrder; k++)
                    {
                        decimal price = 15 + (itemCounter * 2);
                        int qty = (itemCounter % 5) + 1;

                        items.Add(new OrderItem
                        {
                            Id = itemCounter.ToString(),
                            OrderId = orderId,
                            ProductId = ((itemCounter % 50) + 1).ToString(),
                            Quantity = qty,
                            UnitPrice = price
                        });

                        totalAmount += price * qty;
                        itemCounter++;
                    }

                    orders.Add(new Order
                    {
                        Id = orderId,
                        CustomerId = customerId,
                        OrderDate = new DateTime(2026, 1, 1).AddHours(orderCounter),
                        TotalAmount = totalAmount
                    });

                    orderCounter++;
                }
            }
            return (orders, items);
        }
    }
}
