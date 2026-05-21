using ComputerStore.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ComputerStore.IntegrationTests;

public class TestApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var databaseName = $"ComputerStoreTests-{Guid.NewGuid()}";
            var dbProviderServices = services
                .Where(service => service.ServiceType.FullName?.Contains("IDbContextOptionsConfiguration") == true)
                .ToList();

            foreach (var service in dbProviderServices)
            {
                services.Remove(service);
            }

            services.RemoveAll<StoreDbContext>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<DbContextOptions<StoreDbContext>>();

            services.AddDbContext<StoreDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));
        });
    }
}
