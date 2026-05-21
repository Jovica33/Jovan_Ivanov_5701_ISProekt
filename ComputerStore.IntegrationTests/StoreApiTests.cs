using System.Net;
using System.Net.Http.Json;
using ComputerStore.Application.Dtos;

namespace ComputerStore.IntegrationTests;

public class StoreApiTests
{
    [Fact]
    public async Task ImportStock_ThenCalculateDiscount_Works()
    {
        await using var factory = new TestApplicationFactory();
        var client = factory.CreateClient();

        var importResponse = await client.PostAsJsonAsync("/api/stock/import", new List<StockImportItemRequest>
        {
            new StockImportItemRequest
            {
                Name = "Intel's Core i9-9900K",
                Categories = new List<string> { "CPU" },
                Price = 475.99m,
                Quantity = 2
            }
        });

        Assert.True(
            importResponse.StatusCode == HttpStatusCode.OK,
            await importResponse.Content.ReadAsStringAsync());

        var products = await client.GetFromJsonAsync<List<ProductDto>>("/api/products");
        var cpu = Assert.Single(products!);

        var discountResponse = await client.PostAsJsonAsync("/api/discounts/calculate", new BasketDiscountRequest
        {
            Items = new List<BasketItemRequest>
            {
                new BasketItemRequest { ProductId = cpu.Id, Quantity = 2 }
            }
        });

        Assert.True(
            discountResponse.StatusCode == HttpStatusCode.OK,
            await discountResponse.Content.ReadAsStringAsync());

        var discount = await discountResponse.Content.ReadFromJsonAsync<BasketDiscountResult>();
        Assert.Equal(23.80m, discount!.DiscountTotal);
        Assert.Equal(928.18m, discount.Total);
    }

    [Fact]
    public async Task CategoryPost_ReturnsFriendlyError_WhenNameIsMissing()
    {
        await using var factory = new TestApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/categories", new CreateCategoryRequest
        {
            Name = ""
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Category name is required", body);
    }
}
