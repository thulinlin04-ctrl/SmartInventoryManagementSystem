using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Domain.Features.MasterData;
using SmartInventoryManagementSystem.Model.Admin;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/masterdata")]
public sealed class MasterDataController(MasterDataService masterData) : AdminControllerBase
{
    [HttpGet("categories")]
    public async Task<IActionResult> ListCategories() => Ok(await masterData.ListCategoriesAsync(BusinessId));

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest req) =>
        FromResult(await masterData.CreateCategoryAsync(BusinessId, req));

    [HttpDelete("categories/{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id) =>
        FromResult(await masterData.DeleteCategoryAsync(BusinessId, id));

    [HttpGet("units")]
    public async Task<IActionResult> ListUnits() => Ok(await masterData.ListUnitsAsync(BusinessId));

    [HttpPost("units")]
    public async Task<IActionResult> CreateUnit([FromBody] CreateUnitRequest req) =>
        FromResult(await masterData.CreateUnitAsync(BusinessId, req));

    [HttpDelete("units/{id:int}")]
    public async Task<IActionResult> DeleteUnit(int id) =>
        FromResult(await masterData.DeleteUnitAsync(BusinessId, id));

    [HttpGet("suppliers")]
    public async Task<IActionResult> ListSuppliers() => Ok(await masterData.ListSuppliersAsync(BusinessId));

    [HttpPost("suppliers")]
    public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierRequest req) =>
        FromResult(await masterData.CreateSupplierAsync(BusinessId, req));

    [HttpDelete("suppliers/{id:int}")]
    public async Task<IActionResult> DeleteSupplier(int id) =>
        FromResult(await masterData.DeleteSupplierAsync(BusinessId, id));
}
