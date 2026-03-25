using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services;

public class OrderServices : IOrderServices
{
    private readonly IMapper _mapper;
    private readonly IBasketRepository _basketRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderServices(IMapper mapper , IBasketRepository basketRepository , IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _basketRepository = basketRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<orderToReturnDTO>> CreateOrderAsync(OrderDTO orderDTO, string email)
    {
        var OrderAddress = _mapper.Map<OrderAddress>(orderDTO.Address);
        var basket = await _basketRepository.GetBasketAsync(orderDTO.BasketId);

        if (basket is null) return Error.NotFound("Basket.NotFound" , $"The Basket With Id : {orderDTO.BasketId} Is Not Found");

        List<OrderItem> OrderItems = new List<OrderItem>();

        foreach (var item in basket.Items)
        {
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(item.Id);
            if (product is null) return Error.NotFound("Product.NotFound", $"The Product With Id : {product.Id} Is Not Found");
            OrderItems.Add(CreateOrderItem(item, product));
        }

        var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(orderDTO.DeliveryMethodId);

        if(deliveryMethod is null) Error.NotFound("DeliveryMethod.NotFound", $"The DeliveryMethod With Id : {orderDTO.DeliveryMethodId} Is Not Found");

        var subTotal = OrderItems.Sum(i=>i.Price * i.Quantity);

        var order = new Order()
        {
            Address = OrderAddress,
            DeliveryMethod = deliveryMethod,
            SubTotal = subTotal,
            Items = OrderItems ,
            UserEmail = email

        };

       await _unitOfWork.GetRepository<Order, Guid>().AddAsync(order);
     var result=  await _unitOfWork.SaveChangesAsync() < 0;
        if (result)
            return Error.Failuer("Order.Failuer" , "Order Can Not Be Created");

        return _mapper.Map<orderToReturnDTO>(order);
      
    }

    private static OrderItem CreateOrderItem(Domain.Entities.BasketModule.BasketItem item, Product product)
    {
        return new OrderItem()
        {
            Product = new ProductItemOrdered()
            {
                ProductId = product.Id,
                PictureUrl = product.PictureUrl,
                ProductName = product.Name
            },
            Price = product.Price,
            Quantity = item.Quantity
        };
    }

    public async Task<IEnumerable<DeliveryMethodDTO>> GetAllDeliveryMehhodsAsync()
    {
        var deliveyMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();
        return _mapper.Map<IEnumerable<DeliveryMethodDTO>>(deliveyMethod);
    }

    public async Task<IEnumerable<orderToReturnDTO>> GetAllOrdersAsync(string email)
    {
        var spec = new OrderSpecifications(email);
        var orders = await _unitOfWork.GetRepository<Order, Guid>().GetAllAsync(spec);
        if (orders is null) return [];
        return _mapper.Map<IEnumerable<orderToReturnDTO>>(orders);
    }

    public async Task<Result<orderToReturnDTO>> GetOrderByIdAsync(Guid id)
    {
        var spec = new OrderSpecifications(id);
        var order = await _unitOfWork.GetRepository<Order , Guid>().GetByIdAsync(spec);
        if (order is null)
            return Error.NotFound("Order.NotFound" , $"Order With Id = {id} Is Not Found");

        return _mapper.Map<orderToReturnDTO>(order);
    }
}
