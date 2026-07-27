namespace AttendanceSystem.Web.Models.Dto;

public record OvertimeRequestDto(
    int Id,
    string UserId,
    string UserName,
    DateTimeOffset StartTime,
    DateTimeOffset EndTime,
    string Reason,
    string Status,
    decimal? ConvertedLeaveHours);

public record CreateOvertimeRequestDto(DateTimeOffset StartTime, DateTimeOffset EndTime, string Reason);
