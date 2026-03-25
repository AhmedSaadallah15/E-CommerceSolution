using AutoMapper;
using E_Commerce.Domain.Entities.BasketModule;
using E_Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Mapping;

public class BasketProfile : Profile
{

    public BasketProfile()
    {
        CreateMap<CustomerBasket , CustomerBasketDTO>().ReverseMap();
        CreateMap<BasketItem , BasketItemDTO>().ReverseMap();
    }
}
