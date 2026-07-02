using System.Threading.Tasks;
using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Http;
using Orders.BusinessLogicLayer.Commands;
//using Orders.BusinessLogicLayer.Queries;
using Orders.PresentationLayer.Protos;
using Orders.SharedResources.DTOs; // Namespace generato dal tuo orders.proto

namespace Orders.PresentationLayer.Services
{
    public class OrderGrpcService : OrderGrpc.OrderGrpcBase
    {
        private readonly IMediator _mediator;

        public OrderGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        // METODO 1: Creazione Ordine
        public override async Task<OrderResponse> CreateOrder(CreateOrderRequest request, ServerCallContext context)
        {
            OrderResponse response = new();
            if (request.Items.Count < 1)
            {
                response.Message = "The Cart is Empty";
                return response;
            }
            decimal tot = 0;
            decimal prezzo = 0;
            try
            {
                tot = decimal.Parse(request.TotalAmount);
                prezzo = decimal.Parse(request.Items[0].UnitPrice);
            }
            catch(Exception ex)
            {

            }
            var command = new CreateOrderCommand(
                request.BusinessName,
                request.VatNumber,
                request.Email,
                tot,
                request.Items.Select(i => new OrderItemDto { ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice =  prezzo}
                 ).ToList() // Trasformiamo in List<OrderItemDto>
            );

            // Se il tuo Command implementa IRequest<OrderResponse>
            
            try
            {
                response.Message = (await _mediator.Send(command)).Message;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                response.Message = ex.Message;
            }

            return response;
        }
        /*
        // METODO 2: Recupero Ordineo che mancava)
        public override async Task<OrderResponse> GetOrderById(OrderLookupModel request, ServerCallContext context)
        {
            // Mandiamo una Query al Business Logic Layer
            var query = new GetOrderByIdQuery(request.OrderId);
            var order = await _mediator.Send(query);

            if (order == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Ordine con ID {request.OrderId} non trovato."));
            }
            
            return new OrderResponse
            {
                OrderId = order.Id,
                Status = "Found",
                Message = $"Ordine recuperato per il cliente ID: {order.CustomerId}"
            }
        }*/
    }
}