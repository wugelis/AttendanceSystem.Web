using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using AttendanceSystem.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers.Api;

[Route("api/v1/overtime-requests")]
public class ApiOvertimeRequestsController(UserManager<ApplicationUser> userManager, IOvertimeRequestService overtimeRequestService)
    : ApiControllerBase(userManager)
{
    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] CreateOvertimeRequestDto dto, CancellationToken ct)
    {
        var result = await overtimeRequestService.SubmitAsync(CurrentUserId, dto, ct);
        return result.Succeeded ? Ok(new { id = result.RequestId }) : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpPost("{id}/withdraw")]
    public async Task<IActionResult> Withdraw(int id, CancellationToken ct)
    {
        var result = await overtimeRequestService.WithdrawAsync(CurrentUserId, id, ct);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy(CancellationToken ct)
        => Ok(await overtimeRequestService.GetMyAsync(CurrentUserId, ct));

    [HttpGet]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAll([FromQuery] string? userId, CancellationToken ct)
        => Ok(await overtimeRequestService.GetAllAsync(userId, ct));
}
