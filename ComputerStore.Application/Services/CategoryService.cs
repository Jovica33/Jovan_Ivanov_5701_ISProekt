using AutoMapper;
using ComputerStore.Application.Common;
using ComputerStore.Application.Dtos;
using ComputerStore.Application.Interfaces;
using ComputerStore.Domain.Entities;

namespace ComputerStore.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IStoreRepository _repository;
    private readonly IMapper _mapper;

    public CategoryService(IStoreRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var categories = await _repository.GetCategoriesAsync();
        return _mapper.Map<List<CategoryDto>>(categories);
    }

    public async Task<ServiceResult<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _repository.GetCategoryByIdAsync(id);
        if (category is null)
        {
            return ServiceResult<CategoryDto>.Fail("Category was not found.", 404);
        }

        return ServiceResult<CategoryDto>.Ok(_mapper.Map<CategoryDto>(category));
    }

    public async Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryRequest request)
    {
        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResult<CategoryDto>.Fail("Category name is required.");
        }

        var existingCategory = await _repository.GetCategoryByNameAsync(name);
        if (existingCategory is not null)
        {
            return ServiceResult<CategoryDto>.Fail("A category with this name already exists.", 409);
        }

        var category = new Category
        {
            Name = name,
            Description = request.Description
        };

        await _repository.AddCategoryAsync(category);
        await _repository.SaveChangesAsync();

        return ServiceResult<CategoryDto>.Ok(_mapper.Map<CategoryDto>(category));
    }

    public async Task<ServiceResult<CategoryDto>> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        var category = await _repository.GetCategoryByIdAsync(id);
        if (category is null)
        {
            return ServiceResult<CategoryDto>.Fail("Category was not found.", 404);
        }

        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            return ServiceResult<CategoryDto>.Fail("Category name is required.");
        }

        var existingCategory = await _repository.GetCategoryByNameAsync(name);
        if (existingCategory is not null && existingCategory.Id != id)
        {
            return ServiceResult<CategoryDto>.Fail("A category with this name already exists.", 409);
        }

        category.Name = name;
        category.Description = request.Description;
        await _repository.SaveChangesAsync();

        return ServiceResult<CategoryDto>.Ok(_mapper.Map<CategoryDto>(category));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var category = await _repository.GetCategoryByIdAsync(id);
        if (category is null)
        {
            return ServiceResult<bool>.Fail("Category was not found.", 404);
        }

        if (await _repository.CategoryIsUsedAsync(id))
        {
            return ServiceResult<bool>.Fail("Category cannot be deleted because products are using it.", 409);
        }

        _repository.RemoveCategory(category);
        await _repository.SaveChangesAsync();

        return ServiceResult<bool>.Ok(true);
    }
}
