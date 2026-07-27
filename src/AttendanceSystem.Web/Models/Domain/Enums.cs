namespace AttendanceSystem.Web.Models.Domain;

public enum AttendanceStatus
{
    Normal,
    Late,
    EarlyLeave,
    Missing
}

public enum LeaveType
{
    Annual,
    Compensatory,
    Sick,
    Personal,
    Other
}

public enum RequestStatus
{
    PendingApproval,
    Approved,
    Rejected,
    Withdrawn
}

public enum ApprovalRequestType
{
    LeaveRequest,
    OvertimeRequest,
    LeaveCancellation
}

public enum ApprovalAction
{
    Submitted,
    Approved,
    Rejected,
    Withdrawn
}

public enum EmailNotificationType
{
    NewUserPassword
}

public enum EmailNotificationStatus
{
    Sent,
    Failed
}
