using ComputerStore.Domain.Entities;

namespace ComputerStore.Application.Interfaces;

public interface IStoreRepository
{
    Task<List<Category>> GetCategoriesAsync();

    Task<Category?> GetCategoryByIdAsync(int id);

    Task<Category?> GetCategoryByNameAsync(string name);

    Task<List<Category>> GetCategoriesByIdsAsync(List<int> ids);

    Task<bool> CategoryIsUsedAsync(int id);

    Task AddCategoryAsync(Category category);

    Task<List<Product>> GetProductsAsync();

    Task<List<Product>> GetProductsByIdsAsync(List<int> ids);

    Task<Product?> GetProductByIdAsync(int id);

    Task<Product?> GetProductByNameAsync(string name);

    Task AddProductAsync(Product product);

    void RemoveCategory(Category category);

    void RemoveProduct(Product product);

    Task SaveChangesAsync();
}
