using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers.Api;

[Route("api/v1/approvals")]
public class ApiApprovalsController(UserManager<ApplicationUser> userManager, IApprovalService approvalService)
    : ApiControllerBase(userManager)
{
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending(CancellationToken ct)
        => Ok(await approvalService.GetPendingForApproverAsync(CurrentUserId, ct));

    [HttpPost("leave-requests/{id}/approve")]
    public async Task<IActionResult> ApproveLeave(int id, [FromBody] ApprovalCommentDto? dto, CancellationToken ct)
    {
        var result = await approvalService.ApproveAsync(ApprovalRequestType.LeaveRequest, id, CurrentUserId, dto?.Comment, ct);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpPost("leave-requests/{id}/reject")]
    public async Task<IActionResult> RejectLeave(int id, [FromBody] ApprovalCommentDto dto, CancellationToken ct)
    {
        var result = await approvalService.RejectAsync(ApprovalRequestType.LeaveRequest, id, CurrentUserId, dto.Comment ?? string.Empty, ct);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpGet("leave-requests/{id}/history")]
    public async Task<IActionResult> GetLeaveHistory(int id, CancellationToken ct)
        => Ok(await approvalService.GetHistoryAsync(ApprovalRequestType.LeaveRequest, id, ct));

    [HttpPost("overtime-requests/{id}/approve")]
    public async Task<IActionResult> ApproveOvertime(int id, [FromBody] ApprovalCommentDto? dto, CancellationToken ct)
    {
        var result = await approvalService.ApproveAsync(ApprovalRequestType.OvertimeRequest, id, CurrentUserId, dto?.Comment, ct);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpPost("overtime-requests/{id}/reject")]
    public async Task<IActionResult> RejectOvertime(int id, [FromBody] ApprovalCommentDto dto, CancellationToken ct)
    {
        var result = await approvalService.RejectAsync(ApprovalRequestType.OvertimeRequest, id, CurrentUserId, dto.Comment ?? string.Empty, ct);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpGet("overtime-requests/{id}/history")]
    public async Task<IActionResult> GetOvertimeHistory(int id, CancellationToken ct)
        => Ok(await approvalService.GetHistoryAsync(ApprovalRequestType.OvertimeRequest, id, ct));
}

public record ApprovalCommentDto(string? Comment);
