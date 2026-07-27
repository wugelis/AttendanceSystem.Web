using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

public interface IApprovalService
{
    Task<ApprovalActionResult> CreateStepForLeaveRequestAsync(LeaveRequest request, CancellationToken ct = default);
    Task<ApprovalActionResult> CreateStepForOvertimeRequestAsync(OvertimeRequest request, CancellationToken ct = default);
    Task<List<PendingApprovalItemDto>> GetPendingForApproverAsync(string approverId, CancellationToken ct = default);
    Task<ApprovalActionResult> ApproveAsync(ApprovalRequestType requestType, int requestId, string actingUserId, string? comment, CancellationToken ct = default);
    Task<ApprovalActionResult> RejectAsync(ApprovalRequestType requestType, int requestId, string actingUserId, string comment, CancellationToken ct = default);
    Task WithdrawStepsAsync(ApprovalRequestType requestType, int requestId, CancellationToken ct = default);
    Task<List<ApprovalStepDto>> GetHistoryAsync(ApprovalRequestType requestType, int requestId, CancellationToken ct = default);
}

public class ApprovalService(
    ApplicationDbContext db,
    IDelegateService delegateService,
    ILeaveBalanceService leaveBalanceService,
    OvertimeConversionOptions overtimeConversion,
    TimeProvider timeProvider) : IApprovalService
{
    private const int CompensatoryLeaveValidMonths = 6;

    public async Task<ApprovalActionResult> CreateStepForLeaveRequestAsync(LeaveRequest request, CancellationToken ct = default)
    {
        var applicant = await db.Users.FindAsync([request.UserId], ct);
        if (applicant?.ManagerId is null)
        {
            return new ApprovalActionResult(false, "尚未設定直屬主管，無法送出簽核");
        }

        db.ApprovalSteps.Add(new ApprovalStep
        {
            RequestType = ApprovalRequestType.LeaveRequest,
            LeaveRequestId = request.Id,
            StepOrder = 1,
            ApproverId = applicant.ManagerId,
            Action = ApprovalAction.Submitted,
        });
        await db.SaveChangesAsync(ct);
        return new ApprovalActionResult(true, null);
    }

    public async Task<ApprovalActionResult> CreateStepForOvertimeRequestAsync(OvertimeRequest request, CancellationToken ct = default)
    {
        var applicant = await db.Users.FindAsync([request.UserId], ct);
        if (applicant?.ManagerId is null)
        {
            return new ApprovalActionResult(false, "尚未設定直屬主管，無法送出簽核");
        }

        db.ApprovalSteps.Add(new ApprovalStep
        {
            RequestType = ApprovalRequestType.OvertimeRequest,
            OvertimeRequestId = request.Id,
            StepOrder = 1,
            ApproverId = applicant.ManagerId,
            Action = ApprovalAction.Submitted,
        });
        await db.SaveChangesAsync(ct);
        return new ApprovalActionResult(true, null);
    }

    public async Task<List<PendingApprovalItemDto>> GetPendingForApproverAsync(string approverId, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var delegatedForIds = await delegateService.GetActiveDelegatorsForAsync(approverId, today, ct);
        var approverIds = new List<string> { approverId }.Concat(delegatedForIds).Distinct().ToList();

        var steps = await db.ApprovalSteps
            .Include(s => s.Approver)
            .Include(s => s.LeaveRequest).ThenInclude(l => l!.User)
            .Include(s => s.OvertimeRequest).ThenInclude(o => o!.User)
            .Where(s => approverIds.Contains(s.ApproverId) && s.Action == ApprovalAction.Submitted)
            .OrderBy(s => s.Id)
            .ToListAsync(ct);

        return steps.Select(s =>
        {
            var isDelegated = s.ApproverId != approverId;
            if (s.RequestType == ApprovalRequestType.LeaveRequest && s.LeaveRequest is not null)
            {
                var lr = s.LeaveRequest;
                var kind = lr.CancelsLeaveRequestId is null ? "請假" : "銷假";
                return new PendingApprovalItemDto(
                    "LeaveRequest",
                    lr.Id,
                    lr.UserId,
                    lr.User?.FullName ?? string.Empty,
                    $"{kind}｜{lr.LeaveType}｜{lr.StartTime:yyyy/MM/dd HH:mm} - {lr.EndTime:yyyy/MM/dd HH:mm}（{lr.Hours} 小時）",
                    lr.StartTime,
                    isDelegated,
                    isDelegated ? s.Approver?.FullName : null);
            }
            else
            {
                var or = s.OvertimeRequest!;
                return new PendingApprovalItemDto(
                    "OvertimeRequest",
                    or.Id,
                    or.UserId,
                    or.User?.FullName ?? string.Empty,
                    $"加班｜{or.StartTime:yyyy/MM/dd HH:mm} - {or.EndTime:yyyy/MM/dd HH:mm}",
                    or.StartTime,
                    isDelegated,
                    isDelegated ? s.Approver?.FullName : null);
            }
        }).ToList();
    }

    public async Task<ApprovalActionResult> ApproveAsync(ApprovalRequestType requestType, int requestId, string actingUserId, string? comment, CancellationToken ct = default)
    {
        var step = await FindPendingStepAsync(requestType, requestId, ct);
        if (step is null)
        {
            return new ApprovalActionResult(false, "找不到待簽核的申請");
        }

        var authResult = await AuthorizeActorAsync(step, actingUserId, ct);
        if (!authResult.Succeeded)
        {
            return authResult;
        }

        step.Action = ApprovalAction.Approved;
        step.ActionTime = timeProvider.GetLocalNow();
        step.ActualApproverId = actingUserId;
        step.Comment = comment;

        if (requestType == ApprovalRequestType.LeaveRequest)
        {
            var request = await db.LeaveRequests.FirstAsync(l => l.Id == requestId, ct);
            request.Status = RequestStatus.Approved;

            if (request.CancelsLeaveRequestId is { } originalId)
            {
                var original = await db.LeaveRequests.FindAsync([originalId], ct);
                if (original is not null)
                {
                    await leaveBalanceService.RestoreAsync(request.UserId, original.LeaveType, original.Hours, ct);
                }
            }
            else
            {
                await leaveBalanceService.TryDeductAsync(request.UserId, request.LeaveType, request.Hours, ct);
            }
        }
        else
        {
            var request = await db.OvertimeRequests.FirstAsync(o => o.Id == requestId, ct);
            request.Status = RequestStatus.Approved;

            var hours = (decimal)(request.EndTime - request.StartTime).TotalHours * overtimeConversion.Ratio;
            request.ConvertedLeaveHours = hours;
            var expireDate = DateOnly.FromDateTime(request.StartTime.DateTime).AddMonths(CompensatoryLeaveValidMonths);
            await leaveBalanceService.AddCompensatoryHoursAsync(request.UserId, hours, request.Id, expireDate, ct);
        }

        await db.SaveChangesAsync(ct);
        return new ApprovalActionResult(true, null);
    }

    public async Task<ApprovalActionResult> RejectAsync(ApprovalRequestType requestType, int requestId, string actingUserId, string comment, CancellationToken ct = default)
    {
        var step = await FindPendingStepAsync(requestType, requestId, ct);
        if (step is null)
        {
            return new ApprovalActionResult(false, "找不到待簽核的申請");
        }

        var authResult = await AuthorizeActorAsync(step, actingUserId, ct);
        if (!authResult.Succeeded)
        {
            return authResult;
        }

        step.Action = ApprovalAction.Rejected;
        step.ActionTime = timeProvider.GetLocalNow();
        step.ActualApproverId = actingUserId;
        step.Comment = comment;

        if (requestType == ApprovalRequestType.LeaveRequest)
        {
            var request = await db.LeaveRequests.FirstAsync(l => l.Id == requestId, ct);
            request.Status = RequestStatus.Rejected;
        }
        else
        {
            var request = await db.OvertimeRequests.FirstAsync(o => o.Id == requestId, ct);
            request.Status = RequestStatus.Rejected;
        }

        await db.SaveChangesAsync(ct);
        return new ApprovalActionResult(true, null);
    }

    public async Task WithdrawStepsAsync(ApprovalRequestType requestType, int requestId, CancellationToken ct = default)
    {
        var steps = requestType == ApprovalRequestType.LeaveRequest
            ? await db.ApprovalSteps.Where(s => s.LeaveRequestId == requestId && s.Action == ApprovalAction.Submitted).ToListAsync(ct)
            : await db.ApprovalSteps.Where(s => s.OvertimeRequestId == requestId && s.Action == ApprovalAction.Submitted).ToListAsync(ct);

        foreach (var step in steps)
        {
            step.Action = ApprovalAction.Withdrawn;
            step.ActionTime = timeProvider.GetLocalNow();
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<ApprovalStepDto>> GetHistoryAsync(ApprovalRequestType requestType, int requestId, CancellationToken ct = default)
    {
        var query = db.ApprovalSteps
            .Include(s => s.Approver)
            .Include(s => s.ActualApprover)
            .AsQueryable();

        query = requestType == ApprovalRequestType.LeaveRequest
            ? query.Where(s => s.LeaveRequestId == requestId)
            : query.Where(s => s.OvertimeRequestId == requestId);

        var steps = await query.OrderBy(s => s.StepOrder).ThenBy(s => s.Id).ToListAsync(ct);

        return steps.Select(s => new ApprovalStepDto(
            s.Id,
            s.RequestType.ToString(),
            requestId,
            s.StepOrder,
            s.ApproverId,
            s.Approver?.FullName ?? string.Empty,
            s.ActualApproverId,
            s.ActualApprover?.FullName,
            s.Action.ToString(),
            s.ActionTime,
            s.Comment)).ToList();
    }

    private Task<ApprovalStep?> FindPendingStepAsync(ApprovalRequestType requestType, int requestId, CancellationToken ct)
    {
        return requestType == ApprovalRequestType.LeaveRequest
            ? db.ApprovalSteps.FirstOrDefaultAsync(s => s.LeaveRequestId == requestId && s.Action == ApprovalAction.Submitted, ct)
            : db.ApprovalSteps.FirstOrDefaultAsync(s => s.OvertimeRequestId == requestId && s.Action == ApprovalAction.Submitted, ct);
    }

    private async Task<ApprovalActionResult> AuthorizeActorAsync(ApprovalStep step, string actingUserId, CancellationToken ct)
    {
        if (step.ApproverId == actingUserId)
        {
            return new ApprovalActionResult(true, null);
        }

        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var delegatedForIds = await delegateService.GetActiveDelegatorsForAsync(actingUserId, today, ct);
        if (delegatedForIds.Contains(step.ApproverId))
        {
            return new ApprovalActionResult(true, null);
        }

        return new ApprovalActionResult(false, "您沒有權限簽核此申請");
    }
}
