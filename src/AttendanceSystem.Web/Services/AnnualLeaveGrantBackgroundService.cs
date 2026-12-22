using AttendanceSystem.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

/// <summary>每日掃描在職員工，確保當年度年假已發放（涵蓋既有帳號的補發與跨年度續發）。</summary>
public class AnnualLeaveGrantBackgroundService(IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await GrantForAllActiveUsersAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                // 背景發放失敗不應中斷應用程式；下一次週期會再嘗試。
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

    private async Task GrantForAllActiveUsersAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var leaveBalanceService = scope.ServiceProvider.GetRequiredService<ILeaveBalanceService>();

        var activeUserIds = await db.Users.Where(u => u.IsActive).Select(u => u.Id).ToListAsync(ct);
        foreach (var userId in activeUserIds)
        {
            await leaveBalanceService.EnsureAnnualLeaveGrantedAsync(userId, ct);
        }
    }
}
