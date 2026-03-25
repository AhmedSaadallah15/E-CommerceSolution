using AutoMapper;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Services.Exceptions;
using E_Commerce.Services.Specifications;
using E_Commerce.Services_Abstraction;
using E_Commerce.Shared;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.ProductDTOs;

namespace E_Commerce.Services;

public class ProductServices : IProductServices
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductServices(IUnitOfWork unitOfWork , IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }


    public async Task<IEnumerable<BrandDTO>> GetAllBrands()
    {
        var brands = await _unitOfWork.GetRepository<ProductBrand , int>().GetAllAsync();
        return _mapper.Map<IEnumerable<BrandDTO>>(brands);
    }

    public async Task<PaginatedResult<ProductDTO>> GetAllProducts(ProductQueryParams queryParams)
    {
        var spec = new ProductWithTypeAndBrandSpecification(queryParams);
        var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec);
        var dataToReturn=  _mapper.Map<IEnumerable<ProductDTO>>(products);
        var countOfReturnedData = dataToReturn.Count();
        var newCountSpec = new ProductCountSpecifications(queryParams);
        var countOfAllProducts = await _unitOfWork.GetRepository<Product,int>().CountAsync(newCountSpec);
        return new PaginatedResult<ProductDTO>(queryParams.PageIndex, countOfReturnedData, countOfAllProducts, dataToReturn);
    }

    public async Task<IEnumerable<TypeDTO>> GetAllTypes()
    {
        var types =await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
        return _mapper.Map<IEnumerable<TypeDTO>>(types);
    }

    public async Task<Result<ProductDTO>> GetProdutById(int id)
    {
        var spec = new ProductWithTypeAndBrandSpecification(id);
        var product =await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec);
        if (product is null)
            return Error.NotFound("Product.NotFound" , $"Product With Id = {id} Is Not Found");
        return _mapper.Map<ProductDTO>(product);
    }
} 
