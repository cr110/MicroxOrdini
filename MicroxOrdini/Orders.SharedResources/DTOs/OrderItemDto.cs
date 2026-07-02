using System.Reflection.PortableExecutable;

namespace Orders.SharedResources.DTOs
{
    public class OrderItemDto
    {
        public string ProductId { get; set; }
        public int Quantity{ get; set; }
        public decimal UnitPrice { get; set; }
        /*
        public OrderItemDto(
        string productId,
        int quantity,
        double unitPrice
        )
        {
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
        */
    }
}
