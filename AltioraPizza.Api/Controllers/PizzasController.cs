using Microsoft.AspNetCore.Mvc;
using AltioraPizza.Application.Features.Pizzas.Queries;

namespace AltioraPizza.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PizzaController(GetActiveMenuQuery getActiveMenuQuery) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMenu(CancellationToken ct)
    {
        var menu = await getActiveMenuQuery.ExecuteAsync(ct);
        return Ok(menu);
    }
}