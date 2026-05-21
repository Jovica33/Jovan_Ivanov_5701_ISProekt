using ComputerStore.Application.Common;
using ComputerStore.Application.Dtos;
using ComputerStore.Application.Interfaces;
using ComputerStore.Domain.Entities;

namespace ComputerStore.Application.Services;

public class StockImportService : IStockImportService
{
    private readonly IStoreRepository _repository;

    public StockImportService(IStoreRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServiceResult<StockImportResult>> ImportAsync(List<StockImportItemRequest> request)
    {
        if (request.Count == 0)
        {
            return ServiceResult<StockImportResult>.Fail("Import list cannot be empty.");
        }

        var result = new StockImportResult();

        foreach (var item in request)
        {
            var validationError = ValidateImportItem(item);
            if (validationError is not null)
            {
                return ServiceResult<StockImportResult>.Fail(validationError);
            }

            var categories = new List<Category>();
            foreach (var categoryName in item.Categories.Select(category => category.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var category = await _repository.GetCategoryByNameAsync(categoryName);
                if (category is null)
                {
                    category = new Category { Name = categoryName };
                    await _repository.AddCategoryAsync(category);
                    result.CreatedCategories++;
                }

                categories.Add(category);
            }

            var productName = item.Name.Trim();
            var product = await _repository.GetProductByNameAsync(productName);
            if (product is null)
            {
                product = new Product { Name = productName };
                await _repository.AddProductAsync(product);
                result.CreatedProducts++;
            }

            product.Price = item.Price;
            product.Quantity = item.Quantity;
            product.ProductCategories.Clear();
            foreach (var category in categories)
            {
                product.ProductCategories.Add(new ProductCategory
                {
                    Product = product,
                    Category = category
                });
            }

            result.ImportedProducts++;
        }

        await _repository.SaveChangesAsync();
        return ServiceResult<StockImportResult>.Ok(result);
    }

    private static string? ValidateImportItem(StockImportItemRequest item)
    {
        if (string.IsNullOrWhiteSpace(item.Name))
        {
            return "Every imported product must have a name.";
        }

        if (item.Price <= 0)
        {
            return $"Product '{item.Name}' must have a price greater than zero.";
        }

        if (item.Quantity < 0)
        {
            return $"Product '{item.Name}' cannot have negative stock quantity.";
        }

        if (item.Categories.Count == 0 || item.Categories.Any(string.IsNullOrWhiteSpace))
        {
            return $"Product '{item.Name}' must have at least one category.";
        }

        return null;
    }
}
