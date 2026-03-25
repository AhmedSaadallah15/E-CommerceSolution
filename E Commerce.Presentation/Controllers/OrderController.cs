using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers;

public class OrderController : ApiBaseController
{
    private readonly IOrderServices _orderServices;

    public OrderController(IOrderServices orderServices)
    {
        _orderServices = orderServices;
    }


    [Authorize]
    [HttpPost]

    public async Task<ActionResult<orderToReturnDTO>> CreateOrder(OrderDTO orderDTO)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);

        var order = await _orderServices.CreateOrderAsync(orderDTO , email!);

        return Ok(order);
    }
    [Authorize]
    [HttpGet("deliveryMethods")]
    public async Task<ActionResult<IEnumerable<DeliveryMethodDTO>>> GetAllDeliveryMethods()
    {
        var deliveryMethod =await _orderServices.GetAllDeliveryMehhodsAsync();
        return Ok(deliveryMethod);
    }
    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<orderToReturnDTO>>> GetAllOrders()
    {
        var Email = User.FindFirstValue(ClaimTypes.Email);
        var orders =await _orderServices.GetAllOrdersAsync(Email!);
        return Ok(orders);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<orderToReturnDTO>> GetOrderById(Guid id)
    {
        var order =await _orderServices.GetOrderByIdAsync(id);
        return HandleReslut<orderToReturnDTO>(order);
    }

}
