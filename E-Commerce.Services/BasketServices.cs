using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.BasketModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services;

public class BasketServices: IBasketServices
{
    private readonly IBasketRepository _basketRepository;
    private readonly IMapper _mapper;

    public BasketServices(IBasketRepository basketRepository , IMapper mapper)
    {
        _basketRepository = basketRepository;
        _mapper = mapper;
    }

    public async Task<CustomerBasketDTO> CreateOrUpdateBasketAsync(CustomerBasketDTO customerBasketDTO)
    {
        var mappedBasket = _mapper.Map<CustomerBasket>(customerBasketDTO);
        var basket = await _basketRepository.CreateOrUpdateBasketAsync(mappedBasket);

        return _mapper.Map<CustomerBasketDTO>(basket);
    }

    public async Task<bool> DeleteBasketAsync(string id) => await _basketRepository.DeleteBasketAsync(id);
   

    public async Task<CustomerBasketDTO?> GetBasketAsync(string id)
    {
        var basket = await _basketRepository.GetBasketAsync(id);
        if (basket is null)
            throw new BasketNotFoundException(id);
        return _mapper.Map<CustomerBasketDTO>(basket);
    }
}
