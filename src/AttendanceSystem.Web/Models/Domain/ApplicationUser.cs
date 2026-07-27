using Microsoft.AspNetCore.Identity;

namespace AttendanceSystem.Web.Models.Domain;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public string? ManagerId { get; set; }
    public ApplicationUser? Manager { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();
}

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Employee = "Employee";
}
