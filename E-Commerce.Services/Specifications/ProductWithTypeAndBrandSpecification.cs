using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services.Specifications;

public class ProductWithTypeAndBrandSpecification : BaseSpecifications<Product , int>
{
    public ProductWithTypeAndBrandSpecification(int id):base(x=>x.Id == id)
    {
        AddInclude(x => x.ProductType);
        AddInclude(x => x.ProductBrand);
    }

    public ProductWithTypeAndBrandSpecification(ProductQueryParams queryParams , bool dashboard = false) 
        :base(ProductSpecificationsHelper.GetProductCriteria(queryParams))
    {
        AddInclude(x=>x.ProductType);
        AddInclude(x=>x.ProductBrand);


        switch (queryParams.Sort)
        {
            case ProductSortingOptions.NameAsc:
                AddOrderBy(p => p.Name);
                break;

            case ProductSortingOptions.NameDesc:
                AddOrderByDescending(p => p.Name);
                break;

            case ProductSortingOptions.PriceAsc:
                AddOrderBy(p => p.Price);
                break;

            case ProductSortingOptions.PriceDesc:
                AddOrderByDescending(p => p.Price);
                break;

            default:
                AddOrderBy(p => p.Id);
                break;
        }
        if(!dashboard)
            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);

    }

}
