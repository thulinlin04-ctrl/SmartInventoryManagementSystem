using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Domain.Features.Alerts;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/alerts")]
public sealed class AlertsController(AlertsService alerts) : AdminControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? locationId, [FromQuery] string? status, [FromQuery] string? type) =>
        Ok(await alerts.ListAsync(BusinessId, locationId, status, type));

    [HttpPost("{id:int}/resolve")]
    public async Task<IActionResult> Resolve(int id) =>
        FromResult(await alerts.ResolveAsync(BusinessId, id));

    [HttpPost("bulk-resolve")]
    public async Task<IActionResult> BulkResolve() =>
        Ok(new { resolvedCount = await alerts.BulkResolveAsync(BusinessId) });

    [HttpPost("{id:int}/resend")]
    public async Task<IActionResult> Resend(int id) =>
        FromResult(await alerts.ResendAsync(BusinessId, id));
}
