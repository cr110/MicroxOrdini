using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customers.DataAccessLayer.Protos;
using Orders.DataAccessLayer.Interfaces;

namespace Orders.DataAccessLayer.External_Services
{
    public class OrderService : ICustomerService
    {

        private readonly CustomerGrpc.CustomerGrpcClient _client;
        

        public OrderService(CustomerGrpc.CustomerGrpcClient client)
        {
            _client = client;
        }

        public async Task<string> TryToGetCustomerIdByEmailAsync(CustomerIdSearchingByEmail email)
        {
            string responseId = "";
            try
            {
                responseId = (await _client.TryToGetCustomerIdByEmailAsync(new CustomerIdSearchingByEmail { Email = email.Email })).Id;
                return responseId;
            }
            catch (NullReferenceException ex)
            {
                responseId = null;
                return responseId;
            }
        }
    }
}
