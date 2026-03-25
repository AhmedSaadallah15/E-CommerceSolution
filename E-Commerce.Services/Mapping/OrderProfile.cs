using AutoMapper;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Mapping;

public class OrderProfile : Profile
{

	public OrderProfile()
	{
		CreateMap<AddressDTO, OrderAddress>().ReverseMap();

		CreateMap<Order, orderToReturnDTO>()
			.ForMember(dest => dest.DeliveryMethod, opt => opt.MapFrom(src => src.DeliveryMethod.ShortName));

		CreateMap<OrderItem, OrderItemDTO>()
			.ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
			.ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<OrderItemPictureUrlResolver>());

		CreateMap<DeliveryMethod, DeliveryMethodDTO>();

		CreateMap<Order, orderToReturnDTO>();

	}


}
