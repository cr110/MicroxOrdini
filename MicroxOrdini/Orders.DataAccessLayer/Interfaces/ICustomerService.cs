using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customers.DataAccessLayer.Protos;

namespace Orders.DataAccessLayer.Interfaces
{
    public interface ICustomerService
    {
        Task<string> TryToGetCustomerIdByEmailAsync(CustomerIdSearchingByEmail email);
    }
}
