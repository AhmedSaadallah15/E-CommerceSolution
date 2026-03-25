using E_Commerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications;

public class OrderSpecifications:BaseSpecifications<Order , Guid>
{
    public OrderSpecifications(string email):base(x=>x.UserEmail == email)
    {
        AddInclude(x => x.DeliveryMethod);
        AddInclude(x=>x.Items);
        AddOrderByDescending(x => x.OrderDate);
    }


    public OrderSpecifications(Guid id):base(x=>x.Id == id)
    {
        AddInclude(x => x.DeliveryMethod);
        AddInclude(x => x.Items);
        AddOrderByDescending(x => x.OrderDate);
    }


}
