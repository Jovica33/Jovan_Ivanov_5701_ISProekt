using AutoMapper;
using ComputerStore.Application.Common;
using ComputerStore.Application.Dtos;
using ComputerStore.Application.Interfaces;
using ComputerStore.Domain.Entities;

namespace ComputerStore.Application.Services;

public class ProductService : IProductService
{
    private readonly IStoreRepository _repository;
    private readonly IMapper _mapper;

    public ProductService(IStoreRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _repository.GetProductsAsync();
        return _mapper.Map<List<ProductDto>>(products);
    }

    public async Task<ServiceResult<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _repository.GetProductByIdAsync(id);
        if (product is null)
        {
            return ServiceResult<ProductDto>.Fail("Product was not found.", 404);
        }

        return ServiceResult<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
    }

    public async Task<ServiceResult<ProductDto>> CreateAsync(CreateProductRequest request)
    {
        var validationError = await ValidateProductRequestAsync(request.Name, request.Price, request.Quantity, request.CategoryIds);
        if (validationError is not null)
        {
            return ServiceResult<ProductDto>.Fail(validationError);
        }

        var name = request.Name.Trim();
        var existingProduct = await _repository.GetProductByNameAsync(name);
        if (existingProduct is not null)
        {
            return ServiceResult<ProductDto>.Fail("A product with this name already exists.", 409);
        }

        var categories = await _repository.GetCategoriesByIdsAsync(request.CategoryIds.Distinct().ToList());
        var product = new Product
        {
            Name = name,
            Description = request.Description,
            Price = request.Price,
            Quantity = request.Quantity,
            ProductCategories = categories
                .Select(category => new ProductCategory { Category = category })
                .ToList()
        };

        await _repository.AddProductAsync(product);
        await _repository.SaveChangesAsync();

        return ServiceResult<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
    }

    public async Task<ServiceResult<ProductDto>> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _repository.GetProductByIdAsync(id);
        if (product is null)
        {
            return ServiceResult<ProductDto>.Fail("Product was not found.", 404);
        }

        var validationError = await ValidateProductRequestAsync(request.Name, request.Price, request.Quantity, request.CategoryIds);
        if (validationError is not null)
        {
            return ServiceResult<ProductDto>.Fail(validationError);
        }

        var name = request.Name.Trim();
        var existingProduct = await _repository.GetProductByNameAsync(name);
        if (existingProduct is not null && existingProduct.Id != id)
        {
            return ServiceResult<ProductDto>.Fail("A product with this name already exists.", 409);
        }

        var categories = await _repository.GetCategoriesByIdsAsync(request.CategoryIds.Distinct().ToList());

        product.Name = name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Quantity = request.Quantity;
        product.ProductCategories.Clear();
        foreach (var category in categories)
        {
            product.ProductCategories.Add(new ProductCategory
            {
                ProductId = product.Id,
                CategoryId = category.Id,
                Category = category
            });
        }

        await _repository.SaveChangesAsync();

        return ServiceResult<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var product = await _repository.GetProductByIdAsync(id);
        if (product is null)
        {
            return ServiceResult<bool>.Fail("Product was not found.", 404);
        }

        _repository.RemoveProduct(product);
        await _repository.SaveChangesAsync();

        return ServiceResult<bool>.Ok(true);
    }

    private async Task<string?> ValidateProductRequestAsync(string name, decimal price, int quantity, List<int> categoryIds)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Product name is required.";
        }

        if (price <= 0)
        {
            return "Product price must be greater than zero.";
        }

        if (quantity < 0)
        {
            return "Product quantity cannot be negative.";
        }

        if (categoryIds.Count == 0)
        {
            return "At least one category is required.";
        }

        var distinctCategoryIds = categoryIds.Distinct().ToList();
        var categories = await _repository.GetCategoriesByIdsAsync(distinctCategoryIds);
        if (categories.Count != distinctCategoryIds.Count)
        {
            return "One or more selected categories do not exist.";
        }

        return null;
    }
}
