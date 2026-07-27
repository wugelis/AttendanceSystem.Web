using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using AttendanceSystem.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers.Api;

[Route("api/v1/leave-requests")]
public class ApiLeaveRequestsController(UserManager<ApplicationUser> userManager, ILeaveRequestService leaveRequestService)
    : ApiControllerBase(userManager)
{
    [HttpGet("balances")]
    public async Task<IActionResult> GetBalances(CancellationToken ct)
        => Ok(await leaveRequestService.GetBalancesAsync(CurrentUserId, ct));

    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] CreateLeaveRequestDto dto, CancellationToken ct)
    {
        var result = await leaveRequestService.SubmitAsync(CurrentUserId, dto, ct);
        return result.Succeeded ? Ok(new { id = result.RequestId }) : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpPost("{id}/cancellation")]
    public async Task<IActionResult> SubmitCancellation(int id, [FromBody] CancellationRequestDto dto, CancellationToken ct)
    {
        var result = await leaveRequestService.SubmitCancellationAsync(CurrentUserId, id, dto.Reason, ct);
        return result.Succeeded ? Ok(new { id = result.RequestId }) : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpPost("{id}/withdraw")]
    public async Task<IActionResult> Withdraw(int id, CancellationToken ct)
    {
        var result = await leaveRequestService.WithdrawAsync(CurrentUserId, id, ct);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy(CancellationToken ct)
        => Ok(await leaveRequestService.GetMyAsync(CurrentUserId, ct));

    [HttpGet]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAll([FromQuery] string? userId, CancellationToken ct)
        => Ok(await leaveRequestService.GetAllAsync(userId, ct));
}

public record CancellationRequestDto(string Reason);
