using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Domain.Features.Dashboard;
using SmartInventoryManagementSystem.Model.Admin;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/dashboard")]
public sealed class DashboardController(DashboardService dashboard) : AdminControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await dashboard.GetAsync(BusinessId));

    [HttpPost("adjustments/{id:int}/review")]
    public async Task<IActionResult> ReviewAdjustment(int id, [FromBody] ReviewAdjustmentRequest req) =>
        FromResult(await dashboard.ReviewAdjustmentAsync(BusinessId, UserId, id, req.Approve));
}
