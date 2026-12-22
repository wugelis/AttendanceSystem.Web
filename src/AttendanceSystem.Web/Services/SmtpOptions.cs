namespace AttendanceSystem.Web.Services;

public class SmtpOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 25;
    public bool EnableSsl { get; set; }
    public string FromAddress { get; set; } = "noreply@attendance.local";
    public string FromName { get; set; } = "出缺勤管理系統";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public record OvertimeConversionOptions(decimal Ratio);

public record AnnualLeaveOptions(int DaysPerYear);
