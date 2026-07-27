namespace AttendanceSystem.Web.Models.Domain;

public class AttendanceRecord
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public DateOnly WorkDate { get; set; }
    public DateTimeOffset? ClockInTime { get; set; }
    public DateTimeOffset? ClockOutTime { get; set; }

    public AttendanceStatus Status { get; set; } = AttendanceStatus.Normal;
}
