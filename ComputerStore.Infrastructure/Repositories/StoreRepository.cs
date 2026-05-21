using ComputerStore.Application.Interfaces;
using ComputerStore.Domain.Entities;
using ComputerStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ComputerStore.Infrastructure.Repositories;

public class StoreRepository : IStoreRepository
{
    private readonly StoreDbContext _dbContext;

    public StoreRepository(StoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Category>> GetCategoriesAsync()
    {
        return _dbContext.Categories
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    public Task<Category?> GetCategoryByIdAsync(int id)
    {
        return _dbContext.Categories.FirstOrDefaultAsync(category => category.Id == id);
    }

    public Task<Category?> GetCategoryByNameAsync(string name)
    {
        var normalizedName = name.Trim().ToLower();
        return _dbContext.Categories.FirstOrDefaultAsync(category => category.Name.ToLower() == normalizedName);
    }

    public Task<List<Category>> GetCategoriesByIdsAsync(List<int> ids)
    {
        return _dbContext.Categories
            .Where(category => ids.Contains(category.Id))
            .ToListAsync();
    }

    public Task<bool> CategoryIsUsedAsync(int id)
    {
        return _dbContext.ProductCategories.AnyAsync(productCategory => productCategory.CategoryId == id);
    }

    public Task AddCategoryAsync(Category category)
    {
        return _dbContext.Categories.AddAsync(category).AsTask();
    }

    public Task<List<Product>> GetProductsAsync()
    {
        return ProductQuery()
            .OrderBy(product => product.Name)
            .ToListAsync();
    }

    public Task<List<Product>> GetProductsByIdsAsync(List<int> ids)
    {
        return ProductQuery()
            .Where(product => ids.Contains(product.Id))
            .ToListAsync();
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        return ProductQuery().FirstOrDefaultAsync(product => product.Id == id);
    }

    public Task<Product?> GetProductByNameAsync(string name)
    {
        var normalizedName = name.Trim().ToLower();
        return ProductQuery().FirstOrDefaultAsync(product => product.Name.ToLower() == normalizedName);
    }

    public Task AddProductAsync(Product product)
    {
        return _dbContext.Products.AddAsync(product).AsTask();
    }

    public void RemoveCategory(Category category)
    {
        _dbContext.Categories.Remove(category);
    }

    public void RemoveProduct(Product product)
    {
        _dbContext.Products.Remove(product);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    private IQueryable<Product> ProductQuery()
    {
        return _dbContext.Products
            .Include(product => product.ProductCategories)
            .ThenInclude(productCategory => productCategory.Category);
    }
}
