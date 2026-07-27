using AttendanceSystem.Web.Models.Domain;

namespace AttendanceSystem.Web.Models.Dto;

public record LeaveBalanceDto(string LeaveType, decimal Hours);

public record LeaveRequestDto(
    int Id,
    string UserId,
    string UserName,
    string LeaveType,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    decimal Hours,
    string Reason,
    string Status,
    int? CancelsLeaveRequestId);

public record CreateLeaveRequestDto(LeaveType LeaveType, DateTimeOffset StartTime, DateTimeOffset EndTime, string Reason);

public record SubmitResult(bool Succeeded, string? ErrorMessage, int? RequestId);
