using AttendanceSystem.Web.Models.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<OvertimeRequest> OvertimeRequests => Set<OvertimeRequest>();
    public DbSet<ApprovalStep> ApprovalSteps => Set<ApprovalStep>();
    public DbSet<DelegateAssignment> DelegateAssignments => Set<DelegateAssignment>();
    public DbSet<EmailNotificationLog> EmailNotificationLogs => Set<EmailNotificationLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(u => u.Manager)
                .WithMany()
                .HasForeignKey(u => u.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasIndex(a => new { a.UserId, a.WorkDate }).IsUnique();
            entity.HasOne(a => a.User)
                .WithMany(u => u.AttendanceRecords)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<LeaveBalance>(entity =>
        {
            entity.HasOne(l => l.User)
                .WithMany(u => u.LeaveBalances)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(l => l.Hours).HasColumnType("decimal(9,2)");
        });

        builder.Entity<LeaveRequest>(entity =>
        {
            entity.HasOne(l => l.User)
                .WithMany()
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(l => l.Hours).HasColumnType("decimal(9,2)");
        });

        builder.Entity<OvertimeRequest>(entity =>
        {
            entity.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(o => o.ConvertedLeaveHours).HasColumnType("decimal(9,2)");
        });

        builder.Entity<ApprovalStep>(entity =>
        {
            entity.HasOne(a => a.LeaveRequest)
                .WithMany(l => l.ApprovalSteps)
                .HasForeignKey(a => a.LeaveRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.OvertimeRequest)
                .WithMany(o => o.ApprovalSteps)
                .HasForeignKey(a => a.OvertimeRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.Approver)
                .WithMany()
                .HasForeignKey(a => a.ApproverId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.ActualApprover)
                .WithMany()
                .HasForeignKey(a => a.ActualApproverId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DelegateAssignment>(entity =>
        {
            entity.HasOne(d => d.Delegator)
                .WithMany()
                .HasForeignKey(d => d.DelegatorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Delegate)
                .WithMany()
                .HasForeignKey(d => d.DelegateId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<EmailNotificationLog>(entity =>
        {
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
