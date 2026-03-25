using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DTOs.OrderDTOs;

//public record orderToReturnDTO(Guid Id , string UserEmail , 
//    ICollection<OrderItemDTO> OrderItems ,AddressDTO Address ,
//    string DeliveryMethod ,string OrderStatus , DateTimeOffset OrderDate , decimal SubTotal , decimal Total);

public record orderToReturnDTO
{
    public Guid Id { get; init; }
    public string UserEmail { get; init; } = default!;
    public ICollection<OrderItemDTO> OrderItems { get; init; } = [];
    public AddressDTO Address { get; init; } = default!;
    public string DeliveryMethod { get; init; } = default!;
    public string OrderStatus { get; init; } = default!;
    public DateTimeOffset OrderDate { get; init; }
    public decimal SubTotal { get; init; }
    public decimal Total { get; init; }
}
