using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Services;

public interface IUserManagementService
{
    Task<List<UserSummaryDto>> GetAllAsync(CancellationToken ct = default);
    Task<(UserOperationResult Result, string? UserId)> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserOperationResult> UpdateUserAsync(string id, UpdateUserRequest request, CancellationToken ct = default);
    Task<UserOperationResult> DeleteUserAsync(string id, CancellationToken ct = default);
    Task<UserOperationResult> ResendPasswordEmailAsync(string id, CancellationToken ct = default);
    Task<bool> HasOpenRequestsAsync(string userId, CancellationToken ct = default);
}

public class UserManagementService(
    UserManager<ApplicationUser> userManager,
    ApplicationDbContext db,
    IPasswordGeneratorService passwordGenerator,
    IEmailSenderService emailSender,
    ILeaveBalanceService leaveBalanceService) : IUserManagementService
{
    public async Task<List<UserSummaryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await db.Users.Include(u => u.Manager).OrderBy(u => u.FullName).ToListAsync(ct);
        var result = new List<UserSummaryDto>();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            result.Add(new UserSummaryDto(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty,
                roles.FirstOrDefault() ?? AppRoles.Employee,
                user.ManagerId,
                user.Manager?.FullName,
                user.IsActive));
        }
        return result;
    }

    public async Task<(UserOperationResult Result, string? UserId)> CreateUserAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
        {
            return (new UserOperationResult(false, "Email 已被使用"), null);
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            ManagerId = request.ManagerId,
            IsActive = true,
            EmailConfirmed = true,
        };

        var temporaryPassword = passwordGenerator.GenerateTemporaryPassword();
        var createResult = await userManager.CreateAsync(user, temporaryPassword);
        if (!createResult.Succeeded)
        {
            return (new UserOperationResult(false, string.Join("; ", createResult.Errors.Select(e => e.Description))), null);
        }

        var role = request.Role == AppRoles.Admin ? AppRoles.Admin : AppRoles.Employee;
        await userManager.AddToRoleAsync(user, role);

        await leaveBalanceService.EnsureAnnualLeaveGrantedAsync(user.Id, ct);
        await emailSender.SendNewUserPasswordEmailAsync(user, temporaryPassword, ct);

        return (new UserOperationResult(true), user.Id);
    }

    public async Task<UserOperationResult> UpdateUserAsync(string id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return new UserOperationResult(false, "找不到使用者");
        }

        user.FullName = request.FullName;
        user.ManagerId = request.ManagerId;
        user.IsActive = request.IsActive;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return new UserOperationResult(false, string.Join("; ", updateResult.Errors.Select(e => e.Description)));
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        var targetRole = request.Role == AppRoles.Admin ? AppRoles.Admin : AppRoles.Employee;
        if (!currentRoles.Contains(targetRole))
        {
            await userManager.RemoveFromRolesAsync(user, currentRoles);
            await userManager.AddToRoleAsync(user, targetRole);
        }

        return new UserOperationResult(true);
    }

    public async Task<UserOperationResult> DeleteUserAsync(string id, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return new UserOperationResult(false, "找不到使用者");
        }

        user.IsActive = false;
        user.UserName = $"deleted-{user.Id}@attendance.local";
        user.Email = user.UserName;
        await userManager.UpdateAsync(user);
        await userManager.SetLockoutEnabledAsync(user, true);
        await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

        return new UserOperationResult(true);
    }

    public async Task<bool> HasOpenRequestsAsync(string userId, CancellationToken ct = default)
    {
        var hasPendingLeave = await db.LeaveRequests.AnyAsync(l => l.UserId == userId && l.Status == RequestStatus.PendingApproval, ct);
        var hasPendingOvertime = await db.OvertimeRequests.AnyAsync(o => o.UserId == userId && o.Status == RequestStatus.PendingApproval, ct);
        return hasPendingLeave || hasPendingOvertime;
    }

    public async Task<UserOperationResult> ResendPasswordEmailAsync(string id, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null)
        {
            return new UserOperationResult(false, "找不到使用者");
        }

        var temporaryPassword = passwordGenerator.GenerateTemporaryPassword();
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var resetResult = await userManager.ResetPasswordAsync(user, token, temporaryPassword);
        if (!resetResult.Succeeded)
        {
            return new UserOperationResult(false, string.Join("; ", resetResult.Errors.Select(e => e.Description)));
        }

        var sent = await emailSender.SendNewUserPasswordEmailAsync(user, temporaryPassword, ct);
        return sent
            ? new UserOperationResult(true)
            : new UserOperationResult(false, "密碼已重設，但 Email 寄送失敗，請查詢寄送紀錄");
    }
}
