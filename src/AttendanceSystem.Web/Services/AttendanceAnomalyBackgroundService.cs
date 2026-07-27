using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

/// <summary>每日掃描前一天缺卡的在職員工，建立 Missing 狀態的出勤紀錄。</summary>
public class AttendanceAnomalyBackgroundService(IServiceScopeFactory scopeFactory, TimeProvider timeProvider)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await FlagMissingPunchesAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                // 背景掃描失敗不應中斷應用程式；下一次週期會再嘗試。
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task FlagMissingPunchesAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var yesterday = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime.AddDays(-1));
        var activeUserIds = await db.Users.Where(u => u.IsActive).Select(u => u.Id).ToListAsync(ct);
        var existingRecords = await db.AttendanceRecords
            .Where(a => a.WorkDate == yesterday)
            .ToListAsync(ct);
        var existingUserIds = existingRecords.Select(a => a.UserId).ToHashSet();

        foreach (var record in existingRecords)
        {
            if (record.ClockInTime is null || record.ClockOutTime is null)
            {
                record.Status = AttendanceStatus.Missing;
            }
        }

        foreach (var userId in activeUserIds.Except(existingUserIds))
        {
            db.AttendanceRecords.Add(new AttendanceRecord
            {
                UserId = userId,
                WorkDate = yesterday,
                Status = AttendanceStatus.Missing,
            });
        }

        await db.SaveChangesAsync(ct);
    }
}
