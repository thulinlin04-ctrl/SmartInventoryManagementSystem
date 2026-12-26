using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Domain.Features.Staff;
using SmartInventoryManagementSystem.Model.Admin;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/staff")]
public sealed class StaffController(StaffService staff) : AdminControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List() => Ok(await staff.ListAsync(BusinessId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStaffRequest req) =>
        FromResult(await staff.CreateAsync(BusinessId, req));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStaffRequest req) =>
        FromResult(await staff.UpdateAsync(BusinessId, id, req));

    [HttpPost("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id) =>
        FromResult(await staff.ResetPasswordAsync(BusinessId, id));

    [HttpPatch("{id:int}/toggle")]
    public async Task<IActionResult> Toggle(int id) =>
        FromResult(await staff.ToggleActiveAsync(BusinessId, UserId, id));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        FromResult(await staff.DeleteAsync(BusinessId, UserId, id));
}
