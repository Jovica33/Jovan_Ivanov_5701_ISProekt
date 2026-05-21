using ComputerStore.Application.Common;
using ComputerStore.Application.Dtos;

namespace ComputerStore.Application.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();

    Task<ServiceResult<ProductDto>> GetByIdAsync(int id);

    Task<ServiceResult<ProductDto>> CreateAsync(CreateProductRequest request);

    Task<ServiceResult<ProductDto>> UpdateAsync(int id, UpdateProductRequest request);

    Task<ServiceResult<bool>> DeleteAsync(int id);
}
