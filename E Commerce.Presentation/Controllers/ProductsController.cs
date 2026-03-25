

using E_Commerce.Presentation.Attributes;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers;


public class ProductsController : ApiBaseController
{
    private readonly IProductServices _productServices;

    public ProductsController(IProductServices productServices)
    {
        _productServices = productServices;
    }
    [Authorize]
    [HttpGet]
    [RedisCache]
    public async Task<ActionResult<PaginatedResult<ProductDTO>>> GetAllProducts([FromQuery]ProductQueryParams queryParams)
    {
        var products =await _productServices.GetAllProducts(queryParams);
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDTO>> GetProduct(int id)
    {
        var result = await _productServices.GetProdutById(id);
        return HandleReslut<ProductDTO>(result);
        
    }

    [HttpGet("brands")]
    public async Task<ActionResult<IEnumerable<BrandDTO>>> GetBrands()
    {
        var brands = await _productServices.GetAllBrands();
        return Ok(brands);
    }

    [HttpGet("types")]
    public async Task<ActionResult<IEnumerable<TypeDTO>>> GetTypes()
    {
        var types = await _productServices.GetAllTypes();
        return Ok(types);
    }
}
