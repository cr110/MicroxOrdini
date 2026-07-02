using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Orders.DataAccessLayer.Entities;

namespace Orders.DataAccessLayer.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        // CRUD base
        Task<IEnumerable<Order>> GetAllOrdersByCustomerAsync(string id);
        Task<string> CreateNewOrderAsync(Order order);
        //Task<string> AddCustomerAsync(Customer customer);
        //Task<bool> UpdateCustomerAsync(Customer customer);
        //Task<bool> DeleteCustomerAsync(Guid id);
    }
}
