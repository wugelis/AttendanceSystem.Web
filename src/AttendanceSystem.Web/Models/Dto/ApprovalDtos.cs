namespace AttendanceSystem.Web.Models.Dto;

public record ApprovalStepDto(
    int Id,
    string RequestType,
    int RequestId,
    int StepOrder,
    string ApproverId,
    string ApproverName,
    string? ActualApproverId,
    string? ActualApproverName,
    string Action,
    DateTimeOffset? ActionTime,
    string? Comment);

public record PendingApprovalItemDto(
    string RequestType,
    int RequestId,
    string ApplicantId,
    string ApplicantName,
    string Summary,
    DateTimeOffset SubmittedAt,
    bool IsDelegated,
    string? OriginalApproverName);

public record ApprovalActionResult(bool Succeeded, string? ErrorMessage);

public record DelegateAssignmentDto(
    int Id,
    string DelegatorId,
    string DelegatorName,
    string DelegateId,
    string DelegateName,
    DateOnly StartDate,
    DateOnly EndDate);

public record CreateDelegateRequest(string DelegateId, DateOnly StartDate, DateOnly EndDate);
