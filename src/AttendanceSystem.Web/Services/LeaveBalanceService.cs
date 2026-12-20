using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

public interface ILeaveBalanceService
{
    Task<decimal> GetAvailableBalanceAsync(string userId, LeaveType leaveType, CancellationToken ct = default);
    Task<bool> TryDeductAsync(string userId, LeaveType leaveType, decimal hours, CancellationToken ct = default);
    Task RestoreAsync(string userId, LeaveType leaveType, decimal hours, CancellationToken ct = default);
    Task AddCompensatoryHoursAsync(string userId, decimal hours, int sourceOvertimeRequestId, DateOnly expireDate, CancellationToken ct = default);
    Task ExpireOutdatedCompensatoryLeaveAsync(CancellationToken ct = default);
    Task EnsureAnnualLeaveGrantedAsync(string userId, CancellationToken ct = default);
}

public class LeaveBalanceService(ApplicationDbContext db, TimeProvider timeProvider, AnnualLeaveOptions annualLeaveOptions) : ILeaveBalanceService
{
    private const decimal WorkHoursPerDay = 8m;

    public async Task<decimal> GetAvailableBalanceAsync(string userId, LeaveType leaveType, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        return await db.LeaveBalances
            .Where(b => b.UserId == userId && b.LeaveType == leaveType && (b.ExpireDate == null || b.ExpireDate >= today))
            .SumAsync(b => (decimal?)b.Hours, ct) ?? 0m;
    }

    public async Task<bool> TryDeductAsync(string userId, LeaveType leaveType, decimal hours, CancellationToken ct = default)
    {
        var available = await GetAvailableBalanceAsync(userId, leaveType, ct);
        if (available < hours)
        {
            return false;
        }

        DateOnly? expireDate = null;
        if (leaveType == LeaveType.Annual)
        {
            var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
            expireDate = new DateOnly(today.Year, 12, 31);
        }

        db.LeaveBalances.Add(new LeaveBalance
        {
            UserId = userId,
            LeaveType = leaveType,
            Hours = -hours,
            ExpireDate = expireDate,
        });
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task RestoreAsync(string userId, LeaveType leaveType, decimal hours, CancellationToken ct = default)
    {
        db.LeaveBalances.Add(new LeaveBalance
        {
            UserId = userId,
            LeaveType = leaveType,
            Hours = hours,
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task AddCompensatoryHoursAsync(string userId, decimal hours, int sourceOvertimeRequestId, DateOnly expireDate, CancellationToken ct = default)
    {
        db.LeaveBalances.Add(new LeaveBalance
        {
            UserId = userId,
            LeaveType = LeaveType.Compensatory,
            Hours = hours,
            ExpireDate = expireDate,
            SourceOvertimeRequestId = sourceOvertimeRequestId,
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task ExpireOutdatedCompensatoryLeaveAsync(CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var expired = await db.LeaveBalances
            .Where(b => b.LeaveType == LeaveType.Compensatory && b.ExpireDate != null && b.ExpireDate < today && b.Hours > 0)
            .ToListAsync(ct);

        foreach (var balance in expired)
        {
            db.LeaveBalances.Add(new LeaveBalance
            {
                UserId = balance.UserId,
                LeaveType = LeaveType.Compensatory,
                Hours = -balance.Hours,
            });
        }

        if (expired.Count > 0)
        {
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task EnsureAnnualLeaveGrantedAsync(string userId, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var yearEnd = new DateOnly(today.Year, 12, 31);

        var alreadyGranted = await db.LeaveBalances.AnyAsync(b =>
            b.UserId == userId && b.LeaveType == LeaveType.Annual && b.Hours > 0 && b.ExpireDate == yearEnd, ct);
        if (alreadyGranted)
        {
            return;
        }

        db.LeaveBalances.Add(new LeaveBalance
        {
            UserId = userId,
            LeaveType = LeaveType.Annual,
            Hours = annualLeaveOptions.DaysPerYear * WorkHoursPerDay,
            ExpireDate = yearEnd,
        });
        await db.SaveChangesAsync(ct);
    }
}
