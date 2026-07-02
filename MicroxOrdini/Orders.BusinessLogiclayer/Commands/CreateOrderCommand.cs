using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Orders.DataAccessLayer.DTOs;
using Orders.SharedResources.DTOs;

namespace Orders.BusinessLogicLayer.Commands
{
    public record CreateOrderCommand(
        string BusinessName,
        string VatNumber,
        string Email,
        decimal TotalAmount,
        List<OrderItemDto> Items
    ) : IRequest<OrderResult>;
}
