using AutoMapper;
using ComputerStore.Application.Dtos;
using ComputerStore.Domain.Entities;

namespace ComputerStore.Application.Mapping;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Category, CategoryDto>();
        CreateMap<Product, ProductDto>()
            .ForMember(
                destination => destination.Categories,
                options => options.MapFrom(source =>
                    source.ProductCategories.Select(productCategory => productCategory.Category.Name)));
    }
}
