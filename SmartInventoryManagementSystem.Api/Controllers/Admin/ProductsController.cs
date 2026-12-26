using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Domain.Features.Products;
using SmartInventoryManagementSystem.Model.Admin;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/products")]
public sealed class ProductsController(ProductsService products) : AdminControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] int? categoryId) =>
        Ok(await products.ListAsync(BusinessId, search, categoryId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest req) =>
        FromResult(await products.CreateAsync(BusinessId, req));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest req) =>
        FromResult(await products.UpdateAsync(BusinessId, UserId, id, req));

    [HttpPatch("{id:int}/min-threshold")]
    public async Task<IActionResult> UpdateMinThreshold(int id, [FromBody] QuickMinThresholdRequest req) =>
        FromResult(await products.UpdateMinThresholdAsync(BusinessId, id, req));
}
