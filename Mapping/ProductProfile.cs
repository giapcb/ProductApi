using AutoMapper;
using ProductApi.DTOs;
using ProductApi.Models;

namespace ProductApi.Mapping
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<ProductCreateDto, Product>();
        }
    }
}
