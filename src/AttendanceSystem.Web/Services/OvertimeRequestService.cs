using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

public interface IOvertimeRequestService
{
    Task<SubmitResult> SubmitAsync(string userId, CreateOvertimeRequestDto dto, CancellationToken ct = default);
    Task<ApprovalActionResult> WithdrawAsync(string userId, int requestId, CancellationToken ct = default);
    Task<List<OvertimeRequestDto>> GetMyAsync(string userId, CancellationToken ct = default);
    Task<List<OvertimeRequestDto>> GetAllAsync(string? userId, CancellationToken ct = default);
}

public class OvertimeRequestService(ApplicationDbContext db, IApprovalService approvalService) : IOvertimeRequestService
{
    private static readonly TimeOnly StandardWorkStart = new(9, 0);
    private static readonly TimeOnly StandardWorkEnd = new(18, 0);

    public async Task<SubmitResult> SubmitAsync(string userId, CreateOvertimeRequestDto dto, CancellationToken ct = default)
    {
        if (dto.EndTime <= dto.StartTime)
        {
            return new SubmitResult(false, "結束時間須晚於起始時間", null);
        }

        if (dto.StartTime.Date == dto.EndTime.Date)
        {
            var startTod = TimeOnly.FromDateTime(dto.StartTime.DateTime);
            var endTod = TimeOnly.FromDateTime(dto.EndTime.DateTime);
            var overlapsStandardHours = startTod < StandardWorkEnd && endTod > StandardWorkStart;
            if (overlapsStandardHours)
            {
                return new SubmitResult(false, "加班時段與正常班表時段（09:00-18:00）重疊", null);
            }
        }

        var request = new OvertimeRequest
        {
            UserId = userId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Reason = dto.Reason,
            Status = RequestStatus.PendingApproval,
        };
        db.OvertimeRequests.Add(request);
        await db.SaveChangesAsync(ct);

        var approvalResult = await approvalService.CreateStepForOvertimeRequestAsync(request, ct);
        if (!approvalResult.Succeeded)
        {
            db.OvertimeRequests.Remove(request);
            await db.SaveChangesAsync(ct);
            return new SubmitResult(false, approvalResult.ErrorMessage, null);
        }

        return new SubmitResult(true, null, request.Id);
    }

    public async Task<ApprovalActionResult> WithdrawAsync(string userId, int requestId, CancellationToken ct = default)
    {
        var request = await db.OvertimeRequests.FirstOrDefaultAsync(o => o.Id == requestId && o.UserId == userId, ct);
        if (request is null || request.Status != RequestStatus.PendingApproval)
        {
            return new ApprovalActionResult(false, "僅能撤回待簽核的加班單");
        }

        request.Status = RequestStatus.Withdrawn;
        await approvalService.WithdrawStepsAsync(ApprovalRequestType.OvertimeRequest, requestId, ct);
        await db.SaveChangesAsync(ct);
        return new ApprovalActionResult(true, null);
    }

    public async Task<List<OvertimeRequestDto>> GetMyAsync(string userId, CancellationToken ct = default)
    {
        var items = await db.OvertimeRequests.Include(o => o.User)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.Id)
            .ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<List<OvertimeRequestDto>> GetAllAsync(string? userId, CancellationToken ct = default)
    {
        var query = db.OvertimeRequests.Include(o => o.User).AsQueryable();
        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(o => o.UserId == userId);
        }
        var items = await query.OrderByDescending(o => o.Id).ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    private static OvertimeRequestDto ToDto(OvertimeRequest o) => new(
        o.Id,
        o.UserId,
        o.User?.FullName ?? string.Empty,
        o.StartTime,
        o.EndTime,
        o.Reason,
        o.Status.ToString(),
        o.ConvertedLeaveHours);
}
