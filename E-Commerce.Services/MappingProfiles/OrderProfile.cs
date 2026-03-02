using AutoMapper;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.MappingProfiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDTO, OrderAddress>().ReverseMap();

            #region Aliaa
            //CreateMap<Order, OrderToReturnDTO>()
            //    .ForMember(D => D.DeliveryMethod, O => O.MapFrom(src => src.DeliveryMethod.ShortName)); 
            #endregion

            #region gpt
            //CreateMap<Order, OrderToReturnDTO>()
            //    .ForMember(d => d.DeliveryMethod,
            //        o => o.MapFrom(src => src.DeliveryMethod.ShortName))

            //    .ForMember(d => d.OrderStatus,
            //        o => o.MapFrom(src => src.OrderStatus.ToString()))

            //    .ForMember(d => d.Total,
            //        o => o.MapFrom(src => src.GetTotal()));

            #endregion

            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(D => D.ProductName, O => O.MapFrom(S => S.Product.ProductName))
                .ForMember(D => D.PictureUrl, O => O.MapFrom<OrderItemPictureUrlResolver>())
                .ForMember(D => D.Quantity, O => O.MapFrom(S => S.Quantity));

            CreateMap<Order, OrderToReturnDTO>()
                .ForMember(d => d.DeliveryMethod, o => o.MapFrom(src => src.DeliveryMethod.ShortName))

                .ForMember(d => d.OrderStatus, o => o.MapFrom(src => src.OrderStatus.ToString()))

                .ForMember(d => d.Total, o => o.MapFrom(src => src.GetTotal()));
        }
    }
}
