using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Orders.DataAccessLayer.Entities;
using Orders.SharedResources.DTOs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Orders.BusinessLogicLayer.Mapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            /*
            CreateMap<Booking, BookingDto>()
               .ForMember(dest => dest.StartTime,
               opt => opt.MapFrom(src => src.StartTime.ToString(@"hh\:mm")))
                .ReverseMap();*/
            CreateMap<Order, OrderDto>()
                .ReverseMap();
            CreateMap<OrderItem, OrderItemDto>()
                .ReverseMap();
        }
    }
}
