using E_Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction;

public interface IBasketServices
{

    Task<CustomerBasketDTO?> GetBasketAsync(string id);
    Task<bool> DeleteBasketAsync(string id);
    Task<CustomerBasketDTO> CreateOrUpdateBasketAsync(CustomerBasketDTO customerBasketDTO);


}
