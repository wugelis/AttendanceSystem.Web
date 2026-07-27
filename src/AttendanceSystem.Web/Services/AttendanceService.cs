using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

public interface IAttendanceService
{
    Task<ClockActionResult> ClockInAsync(string userId, CancellationToken ct = default);
    Task<ClockActionResult> ClockOutAsync(string userId, CancellationToken ct = default);
    Task<List<AttendanceRecordDto>> GetHistoryAsync(string userId, DateOnly? from, DateOnly? to, CancellationToken ct = default);
    Task<List<AttendanceRecordDto>> GetAllAsync(DateOnly? from, DateOnly? to, string? userId, CancellationToken ct = default);
}

public class AttendanceService(ApplicationDbContext db, TimeProvider timeProvider) : IAttendanceService
{
    private static readonly TimeOnly WorkStartTime = new(9, 0);
    private static readonly TimeOnly WorkEndTime = new(18, 0);

    public async Task<ClockActionResult> ClockInAsync(string userId, CancellationToken ct = default)
    {
        var now = timeProvider.GetLocalNow();
        var today = DateOnly.FromDateTime(now.DateTime);

        var record = await db.AttendanceRecords
            .FirstOrDefaultAsync(a => a.UserId == userId && a.WorkDate == today, ct);

        if (record is { ClockInTime: not null })
        {
            return new ClockActionResult(false, "今日已完成上班打卡", null);
        }

        record ??= new AttendanceRecord { UserId = userId, WorkDate = today };
        record.ClockInTime = now;
        record.Status = TimeOnly.FromDateTime(now.DateTime) > WorkStartTime ? AttendanceStatus.Late : AttendanceStatus.Normal;

        if (record.Id == 0)
        {
            db.AttendanceRecords.Add(record);
        }
        await db.SaveChangesAsync(ct);

        return new ClockActionResult(true, null, ToDto(record, null));
    }

    public async Task<ClockActionResult> ClockOutAsync(string userId, CancellationToken ct = default)
    {
        var now = timeProvider.GetLocalNow();
        var today = DateOnly.FromDateTime(now.DateTime);

        var record = await db.AttendanceRecords
            .FirstOrDefaultAsync(a => a.UserId == userId && a.WorkDate == today, ct);

        if (record is null || record.ClockInTime is null)
        {
            return new ClockActionResult(false, "尚未完成上班打卡", null);
        }

        if (record.ClockOutTime is not null)
        {
            return new ClockActionResult(false, "今日已完成下班打卡", null);
        }

        record.ClockOutTime = now;
        if (TimeOnly.FromDateTime(now.DateTime) < WorkEndTime && record.Status == AttendanceStatus.Normal)
        {
            record.Status = AttendanceStatus.EarlyLeave;
        }

        await db.SaveChangesAsync(ct);
        return new ClockActionResult(true, null, ToDto(record, null));
    }

    public async Task<List<AttendanceRecordDto>> GetHistoryAsync(string userId, DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        var query = db.AttendanceRecords.Include(a => a.User).Where(a => a.UserId == userId);
        query = ApplyDateRange(query, from, to);
        var records = await query.OrderByDescending(a => a.WorkDate).ToListAsync(ct);
        return records.Select(r => ToDto(r, r.User?.FullName)).ToList();
    }

    public async Task<List<AttendanceRecordDto>> GetAllAsync(DateOnly? from, DateOnly? to, string? userId, CancellationToken ct = default)
    {
        var query = db.AttendanceRecords.Include(a => a.User).AsQueryable();
        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(a => a.UserId == userId);
        }
        query = ApplyDateRange(query, from, to);
        var records = await query.OrderByDescending(a => a.WorkDate).ThenBy(a => a.User!.FullName).ToListAsync(ct);
        return records.Select(r => ToDto(r, r.User?.FullName)).ToList();
    }

    private static IQueryable<AttendanceRecord> ApplyDateRange(IQueryable<AttendanceRecord> query, DateOnly? from, DateOnly? to)
    {
        if (from is not null) query = query.Where(a => a.WorkDate >= from);
        if (to is not null) query = query.Where(a => a.WorkDate <= to);
        return query;
    }

    private static AttendanceRecordDto ToDto(AttendanceRecord record, string? userName) => new(
        record.Id,
        record.UserId,
        userName ?? string.Empty,
        record.WorkDate,
        record.ClockInTime,
        record.ClockOutTime,
        record.Status.ToString());
}
