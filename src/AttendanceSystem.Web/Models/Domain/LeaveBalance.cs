namespace AttendanceSystem.Web.Models.Domain;

public class LeaveBalance
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public LeaveType LeaveType { get; set; }
    public decimal Hours { get; set; }
    public DateOnly? ExpireDate { get; set; }

    public int? SourceOvertimeRequestId { get; set; }
}
