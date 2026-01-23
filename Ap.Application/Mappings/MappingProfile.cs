using Ap.Application.DTOs;
using Ap.Domain.Entities.Education;
using AutoMapper;


namespace Ap.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName,
                           opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));

            //CreateMap<CreateProductDto, Product>();
            //CreateMap<UpdateProductDto, Product>();

            //CreateMap<Category, CategoryDto>();
            //CreateMap<CreateCategoryDto, Category>();
        }
    }
}
