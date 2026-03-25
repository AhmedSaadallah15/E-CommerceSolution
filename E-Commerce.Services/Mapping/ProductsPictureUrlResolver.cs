using AutoMapper;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Shared.DTOs.ProductDTOs;
using Microsoft.Extensions.Configuration;

namespace E_Commerce.Services.Mapping;

public class ProductsPictureUrlResolver : IValueResolver<Product, ProductDTO, string>
{
    private readonly IConfiguration _configuration;

    public ProductsPictureUrlResolver(IConfiguration configuration)
    {
        _configuration = configuration;
    }


    public string Resolve(Product source, ProductDTO destination, string destMember, ResolutionContext context)
    {
        if(string.IsNullOrEmpty(source.PictureUrl))
            return string.Empty;

        if (source.PictureUrl.StartsWith("http"))
            return source.PictureUrl;

        var baseUrl = _configuration.GetSection("URLs")["BaseUrl"];

        if(string.IsNullOrEmpty(baseUrl)) 
            return string.Empty;

        var pictureUrl = $"{baseUrl}{source.PictureUrl}";

        return pictureUrl;
    }
}
