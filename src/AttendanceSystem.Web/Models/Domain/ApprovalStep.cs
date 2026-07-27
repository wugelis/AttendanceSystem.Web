namespace AttendanceSystem.Web.Models.Domain;

public class ApprovalStep
{
    public int Id { get; set; }

    public ApprovalRequestType RequestType { get; set; }

    public int? LeaveRequestId { get; set; }
    public LeaveRequest? LeaveRequest { get; set; }

    public int? OvertimeRequestId { get; set; }
    public OvertimeRequest? OvertimeRequest { get; set; }

    public int StepOrder { get; set; } = 1;

    /// <summary>此關卡原本應簽核之主管。</summary>
    public string ApproverId { get; set; } = string.Empty;
    public ApplicationUser? Approver { get; set; }

    /// <summary>實際執行簽核動作者；若由代理人代簽則與 ApproverId 不同。</summary>
    public string? ActualApproverId { get; set; }
    public ApplicationUser? ActualApprover { get; set; }

    public ApprovalAction Action { get; set; } = ApprovalAction.Submitted;
    public DateTimeOffset? ActionTime { get; set; }
    public string? Comment { get; set; }
}
