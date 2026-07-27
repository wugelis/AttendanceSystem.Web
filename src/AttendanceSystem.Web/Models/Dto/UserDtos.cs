namespace AttendanceSystem.Web.Models.Dto;

public record UserSummaryDto(
    string Id,
    string FullName,
    string Email,
    string Role,
    string? ManagerId,
    string? ManagerName,
    bool IsActive);

public record CreateUserRequest(
    string FullName,
    string Email,
    string Role,
    string? ManagerId);

public record UpdateUserRequest(
    string FullName,
    string Role,
    string? ManagerId,
    bool IsActive);

public record UserOperationResult(bool Succeeded, string? ErrorMessage = null);
