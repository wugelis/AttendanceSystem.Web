namespace AttendanceSystem.Web.Models.Dto;

public record AttendanceRecordDto(
    int Id,
    string UserId,
    string UserName,
    DateOnly WorkDate,
    DateTimeOffset? ClockInTime,
    DateTimeOffset? ClockOutTime,
    string Status);

public record ClockActionResult(bool Succeeded, string? ErrorMessage, AttendanceRecordDto? Record);
