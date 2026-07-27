using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

public interface ILeaveRequestService
{
    Task<List<LeaveBalanceDto>> GetBalancesAsync(string userId, CancellationToken ct = default);
    Task<SubmitResult> SubmitAsync(string userId, CreateLeaveRequestDto dto, CancellationToken ct = default);
    Task<SubmitResult> SubmitCancellationAsync(string userId, int originalRequestId, string reason, CancellationToken ct = default);
    Task<ApprovalActionResult> WithdrawAsync(string userId, int requestId, CancellationToken ct = default);
    Task<List<LeaveRequestDto>> GetMyAsync(string userId, CancellationToken ct = default);
    Task<List<LeaveRequestDto>> GetAllAsync(string? userId, CancellationToken ct = default);
}

public class LeaveRequestService(
    ApplicationDbContext db,
    IApprovalService approvalService,
    ILeaveBalanceService leaveBalanceService) : ILeaveRequestService
{
    public async Task<List<LeaveBalanceDto>> GetBalancesAsync(string userId, CancellationToken ct = default)
    {
        var result = new List<LeaveBalanceDto>();
        foreach (var type in new[] { LeaveType.Annual, LeaveType.Compensatory })
        {
            var hours = await leaveBalanceService.GetAvailableBalanceAsync(userId, type, ct);
            result.Add(new LeaveBalanceDto(type.ToString(), hours));
        }
        return result;
    }

    public async Task<SubmitResult> SubmitAsync(string userId, CreateLeaveRequestDto dto, CancellationToken ct = default)
    {
        if (dto.EndTime <= dto.StartTime)
        {
            return new SubmitResult(false, "結束時間須晚於起始時間", null);
        }

        var overlap = await db.LeaveRequests.AnyAsync(l =>
            l.UserId == userId &&
            l.CancelsLeaveRequestId == null &&
            (l.Status == RequestStatus.PendingApproval || l.Status == RequestStatus.Approved) &&
            l.StartTime < dto.EndTime && dto.StartTime < l.EndTime, ct);
        if (overlap)
        {
            return new SubmitResult(false, "請假時段與既有假單重疊", null);
        }

        var hours = (decimal)(dto.EndTime - dto.StartTime).TotalHours;

        if (dto.LeaveType is LeaveType.Annual or LeaveType.Compensatory)
        {
            var available = await leaveBalanceService.GetAvailableBalanceAsync(userId, dto.LeaveType, ct);
            if (available < hours)
            {
                return new SubmitResult(false, "假別餘額不足", null);
            }
        }

        var request = new LeaveRequest
        {
            UserId = userId,
            LeaveType = dto.LeaveType,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Hours = hours,
            Reason = dto.Reason,
            Status = RequestStatus.PendingApproval,
        };
        db.LeaveRequests.Add(request);
        await db.SaveChangesAsync(ct);

        var approvalResult = await approvalService.CreateStepForLeaveRequestAsync(request, ct);
        if (!approvalResult.Succeeded)
        {
            db.LeaveRequests.Remove(request);
            await db.SaveChangesAsync(ct);
            return new SubmitResult(false, approvalResult.ErrorMessage, null);
        }

        return new SubmitResult(true, null, request.Id);
    }

    public async Task<SubmitResult> SubmitCancellationAsync(string userId, int originalRequestId, string reason, CancellationToken ct = default)
    {
        var original = await db.LeaveRequests.FirstOrDefaultAsync(l => l.Id == originalRequestId && l.UserId == userId, ct);
        if (original is null || original.Status != RequestStatus.Approved)
        {
            return new SubmitResult(false, "找不到可銷假的已核准假單", null);
        }

        var request = new LeaveRequest
        {
            UserId = userId,
            LeaveType = original.LeaveType,
            StartTime = original.StartTime,
            EndTime = original.EndTime,
            Hours = original.Hours,
            Reason = reason,
            Status = RequestStatus.PendingApproval,
            CancelsLeaveRequestId = original.Id,
        };
        db.LeaveRequests.Add(request);
        await db.SaveChangesAsync(ct);

        var approvalResult = await approvalService.CreateStepForLeaveRequestAsync(request, ct);
        if (!approvalResult.Succeeded)
        {
            db.LeaveRequests.Remove(request);
            await db.SaveChangesAsync(ct);
            return new SubmitResult(false, approvalResult.ErrorMessage, null);
        }

        return new SubmitResult(true, null, request.Id);
    }

    public async Task<ApprovalActionResult> WithdrawAsync(string userId, int requestId, CancellationToken ct = default)
    {
        var request = await db.LeaveRequests.FirstOrDefaultAsync(l => l.Id == requestId && l.UserId == userId, ct);
        if (request is null || request.Status != RequestStatus.PendingApproval)
        {
            return new ApprovalActionResult(false, "僅能撤回待簽核的假單");
        }

        request.Status = RequestStatus.Withdrawn;
        await approvalService.WithdrawStepsAsync(ApprovalRequestType.LeaveRequest, requestId, ct);
        await db.SaveChangesAsync(ct);
        return new ApprovalActionResult(true, null);
    }

    public async Task<List<LeaveRequestDto>> GetMyAsync(string userId, CancellationToken ct = default)
    {
        var items = await db.LeaveRequests.Include(l => l.User)
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.Id)
            .ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync(string? userId, CancellationToken ct = default)
    {
        var query = db.LeaveRequests.Include(l => l.User).AsQueryable();
        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(l => l.UserId == userId);
        }
        var items = await query.OrderByDescending(l => l.Id).ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    private static LeaveRequestDto ToDto(LeaveRequest l) => new(
        l.Id,
        l.UserId,
        l.User?.FullName ?? string.Empty,
        l.LeaveType.ToString(),
        l.StartTime,
        l.EndTime,
        l.Hours,
        l.Reason,
        l.Status.ToString(),
        l.CancelsLeaveRequestId);
}
