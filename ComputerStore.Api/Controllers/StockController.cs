using ComputerStore.Application.Dtos;
using ComputerStore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStore.Api.Controllers;

[ApiController]
[Route("api/stock")]
public class StockController : ApiControllerBase
{
    private readonly IStockImportService _stockImportService;

    public StockController(IStockImportService stockImportService)
    {
        _stockImportService = stockImportService;
    }

    [HttpPost("import")]
    public async Task<ActionResult<StockImportResult>> Import(List<StockImportItemRequest> request)
    {
        return ToActionResult(await _stockImportService.ImportAsync(request));
    }
}
