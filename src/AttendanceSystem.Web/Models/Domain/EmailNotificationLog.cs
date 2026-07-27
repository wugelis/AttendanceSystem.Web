namespace AttendanceSystem.Web.Models.Domain;

public class EmailNotificationLog
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public EmailNotificationType Type { get; set; }
    public EmailNotificationStatus Status { get; set; }
    public DateTimeOffset SentAt { get; set; }
    public string? ErrorMessage { get; set; }
}
