namespace AttendanceSystem.Web.Models.Domain;

public class OvertimeRequest
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public string Reason { get; set; } = string.Empty;

    public RequestStatus Status { get; set; } = RequestStatus.PendingApproval;

    /// <summary>核准後換算成補休的時數（依公司比例換算後寫入 LeaveBalances）。</summary>
    public decimal? ConvertedLeaveHours { get; set; }

    public ICollection<ApprovalStep> ApprovalSteps { get; set; } = new List<ApprovalStep>();
}
