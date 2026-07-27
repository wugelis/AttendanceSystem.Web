namespace AttendanceSystem.Web.Models.Domain;

public class LeaveRequest
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public LeaveType LeaveType { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public decimal Hours { get; set; }
    public string Reason { get; set; } = string.Empty;

    public RequestStatus Status { get; set; } = RequestStatus.PendingApproval;

    /// <summary>非 null 表示這是一筆針對某已核准假單提出的銷假申請。</summary>
    public int? CancelsLeaveRequestId { get; set; }

    public ICollection<ApprovalStep> ApprovalSteps { get; set; } = new List<ApprovalStep>();
}
