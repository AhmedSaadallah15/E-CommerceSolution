using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction;

public interface IOrderServices
{

    Task<Result<orderToReturnDTO>> CreateOrderAsync(OrderDTO orderDTO , string email );

    Task<IEnumerable<DeliveryMethodDTO>> GetAllDeliveryMehhodsAsync();
    Task<IEnumerable<orderToReturnDTO>> GetAllOrdersAsync(string email);
    Task<Result<orderToReturnDTO>> GetOrderByIdAsync(Guid id);

}
