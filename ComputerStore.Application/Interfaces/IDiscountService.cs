using ComputerStore.Application.Common;
using ComputerStore.Application.Dtos;

namespace ComputerStore.Application.Interfaces;

public interface IDiscountService
{
    Task<ServiceResult<BasketDiscountResult>> CalculateAsync(BasketDiscountRequest request);
}
