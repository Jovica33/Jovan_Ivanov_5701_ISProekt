using ComputerStore.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace ComputerStore.Api.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<T> ToActionResult<T>(ServiceResult<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return StatusCode(result.StatusCode, new { message = result.Error });
    }
}
