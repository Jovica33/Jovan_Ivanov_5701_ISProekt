using ComputerStore.Application.Dtos;
using ComputerStore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStore.Api.Controllers;

[ApiController]
[Route("api/discounts")]
public class DiscountsController : ApiControllerBase
{
    private readonly IDiscountService _discountService;

    public DiscountsController(IDiscountService discountService)
    {
        _discountService = discountService;
    }

    [HttpPost("calculate")]
    public async Task<ActionResult<BasketDiscountResult>> Calculate(BasketDiscountRequest request)
    {
        return ToActionResult(await _discountService.CalculateAsync(request));
    }
}
