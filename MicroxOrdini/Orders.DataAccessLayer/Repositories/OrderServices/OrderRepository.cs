using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Orders.DataAccessLayer.Context;
using Orders.DataAccessLayer.Entities;
using Orders.DataAccessLayer.Repositories.Interfaces;

namespace Orders.DataAccessLayer.Repositories.OrderServices
{
    public class OderRepository : IOrderRepository
    {
        private readonly OrderDbContext _context;

        public OderRepository(OrderDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateNewOrderAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            return order.Id;
        }

        public Task<IEnumerable<Order>> GetAllOrdersByCustomerAsync(string id)
        {
            throw new NotImplementedException();
        }
    }
}
