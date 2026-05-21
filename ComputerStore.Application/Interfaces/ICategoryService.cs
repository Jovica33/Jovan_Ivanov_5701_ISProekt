using ComputerStore.Application.Common;
using ComputerStore.Application.Dtos;

namespace ComputerStore.Application.Interfaces;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();

    Task<ServiceResult<CategoryDto>> GetByIdAsync(int id);

    Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryRequest request);

    Task<ServiceResult<CategoryDto>> UpdateAsync(int id, UpdateCategoryRequest request);

    Task<ServiceResult<bool>> DeleteAsync(int id);
}
