using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.BasketDTOs;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Presentation.Controllers;


public class BasketController : ApiBaseController
{
    private readonly IBasketServices _basketServices;

    public BasketController(IBasketServices basketServices)
    {
        _basketServices = basketServices;
    }

    [HttpPost]

    public async Task<ActionResult<CustomerBasketDTO>> CreateOrUpdateBasket(CustomerBasketDTO customerBasket)
    {
        var basket = await _basketServices.CreateOrUpdateBasketAsync(customerBasket);

        return Ok(basket);
    }

    [HttpGet]
    public async Task<ActionResult<CustomerBasketDTO>> GetBasket(string id)
    {
        var basket = await _basketServices.GetBasketAsync(id);
        return Ok(basket);
    }

    
    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteBasket(string id)
    {
        var basket =await _basketServices.DeleteBasketAsync(id);
        return Ok(basket);
    }
}
