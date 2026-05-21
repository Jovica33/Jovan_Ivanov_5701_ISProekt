using ComputerStore.Application.Common;
using ComputerStore.Application.Dtos;

namespace ComputerStore.Application.Interfaces;

public interface IStockImportService
{
    Task<ServiceResult<StockImportResult>> ImportAsync(List<StockImportItemRequest> request);
}
