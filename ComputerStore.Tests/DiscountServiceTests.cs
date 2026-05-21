using ComputerStore.Application.Dtos;
using ComputerStore.Application.Interfaces;
using ComputerStore.Application.Services;
using ComputerStore.Domain.Entities;

namespace ComputerStore.Tests;

public class DiscountServiceTests
{
    [Fact]
    public async Task CalculateAsync_ReturnsNoDiscount_WhenBuyingSingleProduct()
    {
        var cpu = CreateProduct(1, "CPU", 100m, 5, 1);
        var service = new DiscountService(new FakeStoreRepository(new List<Product> { cpu }));

        var result = await service.CalculateAsync(new BasketDiscountRequest
        {
            Items = new List<BasketItemRequest>
            {
                new BasketItemRequest { ProductId = 1, Quantity = 1 }
            }
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(0m, result.Value!.DiscountTotal);
        Assert.Equal(100m, result.Value.Total);
    }

    [Fact]
    public async Task CalculateAsync_DiscountsOnlyFirstCopy_WhenBuyingTwoOfSameProduct()
    {
        var cpu = CreateProduct(1, "Intel CPU", 475.99m, 5, 1);
        var service = new DiscountService(new FakeStoreRepository(new List<Product> { cpu }));

        var result = await service.CalculateAsync(new BasketDiscountRequest
        {
            Items = new List<BasketItemRequest>
            {
                new BasketItemRequest { ProductId = 1, Quantity = 2 }
            }
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(23.80m, result.Value!.DiscountTotal);
        Assert.Equal(928.18m, result.Value.Total);
    }

    [Fact]
    public async Task CalculateAsync_ReturnsFriendlyError_WhenStockIsTooLow()
    {
        var cpu = CreateProduct(1, "Intel CPU", 475.99m, 1, 1);
        var service = new DiscountService(new FakeStoreRepository(new List<Product> { cpu }));

        var result = await service.CalculateAsync(new BasketDiscountRequest
        {
            Items = new List<BasketItemRequest>
            {
                new BasketItemRequest { ProductId = 1, Quantity = 2 }
            }
        });

        Assert.False(result.IsSuccess);
        Assert.Contains("not enough stock", result.Error);
    }

    private static Product CreateProduct(int id, string name, decimal price, int quantity, int categoryId)
    {
        var category = new Category { Id = categoryId, Name = "CPU" };
        var product = new Product
        {
            Id = id,
            Name = name,
            Price = price,
            Quantity = quantity
        };

        product.ProductCategories.Add(new ProductCategory
        {
            ProductId = id,
            Product = product,
            CategoryId = categoryId,
            Category = category
        });

        return product;
    }

    private class FakeStoreRepository : IStoreRepository
    {
        private readonly List<Product> _products;

        public FakeStoreRepository(List<Product> products)
        {
            _products = products;
        }

        public Task<List<Product>> GetProductsByIdsAsync(List<int> ids)
        {
            return Task.FromResult(_products.Where(product => ids.Contains(product.Id)).ToList());
        }

        public Task<List<Category>> GetCategoriesAsync() => Task.FromResult(new List<Category>());
        public Task<Category?> GetCategoryByIdAsync(int id) => Task.FromResult<Category?>(null);
        public Task<Category?> GetCategoryByNameAsync(string name) => Task.FromResult<Category?>(null);
        public Task<List<Category>> GetCategoriesByIdsAsync(List<int> ids) => Task.FromResult(new List<Category>());
        public Task<bool> CategoryIsUsedAsync(int id) => Task.FromResult(false);
        public Task AddCategoryAsync(Category category) => Task.CompletedTask;
        public Task<List<Product>> GetProductsAsync() => Task.FromResult(_products);
        public Task<Product?> GetProductByIdAsync(int id) => Task.FromResult(_products.FirstOrDefault(product => product.Id == id));
        public Task<Product?> GetProductByNameAsync(string name) => Task.FromResult(_products.FirstOrDefault(product => product.Name == name));
        public Task AddProductAsync(Product product) => Task.CompletedTask;
        public void RemoveCategory(Category category) { }
        public void RemoveProduct(Product product) { }
        public Task SaveChangesAsync() => Task.CompletedTask;
    }
}
