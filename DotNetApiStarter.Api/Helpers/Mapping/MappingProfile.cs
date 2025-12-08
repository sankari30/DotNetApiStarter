using AutoMapper;
using DotNetApiStarter.Api.Models.Common;
using DotNetApiStarter.Api.Models.DTOs;
using DotNetApiStarter.Api.Models.Product;
using DotNetApiStarter.Domain.Entities;

namespace DotNetApiStarter.Api.Helpers.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ProductCreateDto, Product>();
            CreateMap<ProductUpdateDto, Product>();
            CreateMap<Product, ProductResponseDto>();
        }
    }
}
