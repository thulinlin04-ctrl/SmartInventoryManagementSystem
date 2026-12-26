using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartInventoryManagementSystem.Domain.Features.Alerts;
using SmartInventoryManagementSystem.Domain.Features.Settings;
using SmartInventoryManagementSystem.Model.Admin;

namespace SmartInventoryManagementSystem.Api.Controllers.Admin;

[Route("api/admin/settings")]
public sealed class SettingsController(SettingsService settings, AlertNotificationService notifier) : AdminControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => FromResult(await settings.GetAsync(BusinessId));

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateWorkspaceSettingsRequest req) =>
        FromResult(await settings.UpdateAsync(BusinessId, req));

    [HttpPost("test-alert")]
    public async Task<IActionResult> TestAlert() =>
        Ok(await notifier.SendTestAlertAsync(BusinessId));
}
