// AltioraPizza.Api/Controllers/RefundsController.cs
using Microsoft.AspNetCore.Mvc;
using AltioraPizza.Application.Features.Orders.Actions;

namespace AltioraPizza.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RefundsController(ProcessRefundAction processRefundAction) : ControllerBase
{
    [HttpPost("{orderId:int}")]
    public async Task<IActionResult> Refund(int orderId, [FromQuery] string reason, CancellationToken ct)
    {
        await processRefundAction.ExecuteAsync(orderId, reason, ct);
        return NoContent(); // 204 Success with no content is standard for updates
    }
}