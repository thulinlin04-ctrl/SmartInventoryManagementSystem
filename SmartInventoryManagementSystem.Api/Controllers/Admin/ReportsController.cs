using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Domain.Features.Reports;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/reports")]
public sealed class ReportsController(ReportsService reports) : AdminControllerBase
{
    [HttpGet("audit")]
    public async Task<IActionResult> Audit([FromQuery] int? locationId, [FromQuery] string? type) =>
        Ok(await reports.ListAuditLogsAsync(BusinessId, locationId, type));
}
