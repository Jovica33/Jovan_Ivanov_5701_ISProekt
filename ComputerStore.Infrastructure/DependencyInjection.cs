using ComputerStore.Application.Interfaces;
using ComputerStore.Infrastructure.Data;
using ComputerStore.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<StoreDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IStoreRepository, StoreRepository>();

        return services;
    }
}
