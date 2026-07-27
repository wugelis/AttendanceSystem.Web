namespace AttendanceSystem.Web.Models.Domain;

public class DelegateAssignment
{
    public int Id { get; set; }

    public string DelegatorId { get; set; } = string.Empty;
    public ApplicationUser? Delegator { get; set; }

    public string DelegateId { get; set; } = string.Empty;
    public ApplicationUser? Delegate { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
