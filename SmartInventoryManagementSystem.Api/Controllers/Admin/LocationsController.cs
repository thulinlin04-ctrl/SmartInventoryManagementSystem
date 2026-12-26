using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Domain.Features.Locations;
using SmartInventoryManagementSystem.Model.Admin;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/locations")]
public sealed class LocationsController(LocationsService locations) : AdminControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List() => Ok(await locations.ListAsync(BusinessId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLocationRequest req) =>
        FromResult(await locations.CreateAsync(BusinessId, req));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLocationRequest req) =>
        FromResult(await locations.UpdateAsync(BusinessId, id, req));

    [HttpPatch("{id:int}/toggle")]
    public async Task<IActionResult> Toggle(int id) =>
        FromResult(await locations.ToggleActiveAsync(BusinessId, id));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        FromResult(await locations.DeleteAsync(BusinessId, id));
}
