using AutoMapper;
using ComputerStore.Application.Interfaces;
using ComputerStore.Application.Mapping;
using ComputerStore.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(configuration => configuration.AddProfile<ApplicationMappingProfile>());
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IStockImportService, StockImportService>();
        services.AddScoped<IDiscountService, DiscountService>();

        return services;
    }
}
