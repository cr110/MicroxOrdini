using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orders.DataAccessLayer.Entities
{
    public class Order
    {
        public string Id { get; set; }
        public string CustomerId { get; set; } // FK dal microservizio Customers (int)
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }

    public class OrderItem
    {
        public string Id { get; set; }
        public string OrderId { get; set; }
        public string ProductId { get; set; } // FK dal microservizio Products (Guid)
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
