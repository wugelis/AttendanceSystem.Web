using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

public interface IDelegateService
{
    Task<List<DelegateAssignmentDto>> GetForUserAsync(string userId, CancellationToken ct = default);
    Task<ApprovalActionResult> CreateAsync(string delegatorId, CreateDelegateRequest request, CancellationToken ct = default);
    Task<ApprovalActionResult> DeleteAsync(string delegatorId, int id, CancellationToken ct = default);
    Task<List<string>> GetActiveDelegatorsForAsync(string delegateId, DateOnly onDate, CancellationToken ct = default);
}

public class DelegateService(ApplicationDbContext db) : IDelegateService
{
    public async Task<List<DelegateAssignmentDto>> GetForUserAsync(string userId, CancellationToken ct = default)
    {
        var items = await db.DelegateAssignments
            .Include(d => d.Delegator)
            .Include(d => d.Delegate)
            .Where(d => d.DelegatorId == userId)
            .OrderByDescending(d => d.StartDate)
            .ToListAsync(ct);

        return items.Select(ToDto).ToList();
    }

    public async Task<ApprovalActionResult> CreateAsync(string delegatorId, CreateDelegateRequest request, CancellationToken ct = default)
    {
        if (request.EndDate < request.StartDate)
        {
            return new ApprovalActionResult(false, "結束日期不可早於起始日期");
        }

        if (request.DelegateId == delegatorId)
        {
            return new ApprovalActionResult(false, "不可指定自己為代理人");
        }

        var overlaps = await db.DelegateAssignments.AnyAsync(d =>
            d.DelegatorId == delegatorId &&
            d.StartDate <= request.EndDate &&
            d.EndDate >= request.StartDate, ct);

        if (overlaps)
        {
            return new ApprovalActionResult(false, "代理期間與既有設定重疊");
        }

        db.DelegateAssignments.Add(new DelegateAssignment
        {
            DelegatorId = delegatorId,
            DelegateId = request.DelegateId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
        });
        await db.SaveChangesAsync(ct);
        return new ApprovalActionResult(true, null);
    }

    public async Task<ApprovalActionResult> DeleteAsync(string delegatorId, int id, CancellationToken ct = default)
    {
        var item = await db.DelegateAssignments.FirstOrDefaultAsync(d => d.Id == id && d.DelegatorId == delegatorId, ct);
        if (item is null)
        {
            return new ApprovalActionResult(false, "找不到代理設定");
        }
        db.DelegateAssignments.Remove(item);
        await db.SaveChangesAsync(ct);
        return new ApprovalActionResult(true, null);
    }

    public async Task<List<string>> GetActiveDelegatorsForAsync(string delegateId, DateOnly onDate, CancellationToken ct = default)
    {
        return await db.DelegateAssignments
            .Where(d => d.DelegateId == delegateId && d.StartDate <= onDate && d.EndDate >= onDate)
            .Select(d => d.DelegatorId)
            .ToListAsync(ct);
    }

    private static DelegateAssignmentDto ToDto(DelegateAssignment d) => new(
        d.Id,
        d.DelegatorId,
        d.Delegator?.FullName ?? string.Empty,
        d.DelegateId,
        d.Delegate?.FullName ?? string.Empty,
        d.StartDate,
        d.EndDate);
}
