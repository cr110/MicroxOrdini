using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders.SharedResources.DTOs
{
    public class OrderDto
    {
        public string Id { get; set; }
        public string CustomerId { get; set; } // FK dal microservizio Customers (int)
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
