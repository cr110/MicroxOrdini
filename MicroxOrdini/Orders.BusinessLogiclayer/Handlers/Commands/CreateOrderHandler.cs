using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Customers.DataAccessLayer.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Orders.BusinessLogicLayer.Commands;
using Orders.DataAccessLayer.DTOs;
using Orders.DataAccessLayer.Entities;
using Orders.DataAccessLayer.Interfaces;
using Orders.DataAccessLayer.Repositories.Interfaces;
using Orders.SharedResources.DTOs;

namespace Orders.BusinessLogicLayer.Handlers.Commands
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderResult>
    {

        // Qui puoi iniettare il tuo DbContext o i repository se li hai
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;

        public CreateOrderHandler(IOrderRepository orderRepository, ICustomerService customerService, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _customerService = customerService;
            _mapper = mapper;
        }

        public async Task<OrderResult> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            if(request.Items.Count < 1)
            {
                return new OrderResult { OrderId = string.Empty, Status = "404", Message = "The Cart is Empty" };
            }
            string? customerId = "";
            
            try
            {
                customerId = await _customerService.TryToGetCustomerIdByEmailAsync(new CustomerIdSearchingByEmail
                {
                    Email = request.Email,
                    BusinessName = request.BusinessName,
                    VatNumber = request.VatNumber,
                    CreatedAt = Timestamp.FromDateTime(DateTime.UtcNow)
                });
            }
            catch (RpcException ex)
            {
                customerId = null;
                return new OrderResult { OrderId = string.Empty, Status = "404", Message = "Order Was NOT Created" };
                // Gestione errore: se il microservizio Clienti è giù o l'utente non esiste
                //throw new Exception($"Errore durante il recupero del cliente: {ex.Status.Detail}");
            }
            List<OrderItemDto> items = new List<OrderItemDto>();
            request.Items.ForEach(
                i => items.Add(new OrderItemDto { ProductId = i.ProductId, Quantity = i.Quantity, UnitPrice = i.UnitPrice })
                );  
            var newOrderItems = _mapper.Map<List<OrderItem>>(items);
            var newOrder = new Order
            {
                Id = Guid.NewGuid().ToString(),
                OrderDate = DateTime.UtcNow,
                TotalAmount = request.TotalAmount,
                CustomerId = customerId, // Questa è la chiave esterna logica
                Items = newOrderItems
            };

            var ok = await _orderRepository.CreateNewOrderAsync(newOrder);
            return new OrderResult { OrderId = customerId, Status = "201", Message = "Order Created" };

            //newOrder.Id; // Restituiamo l'ID dell'ordine creato
        }
    }
}
