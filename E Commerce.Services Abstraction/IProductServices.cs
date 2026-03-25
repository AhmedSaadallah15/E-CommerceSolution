using E_Commerce.Shared;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services_Abstraction;

public interface IProductServices
{

    Task<PaginatedResult<ProductDTO>> GetAllProducts(ProductQueryParams queryParams);

    Task<Result<ProductDTO>> GetProdutById(int id);

    Task<IEnumerable<TypeDTO>> GetAllTypes();
    Task<IEnumerable<BrandDTO>> GetAllBrands();
}
