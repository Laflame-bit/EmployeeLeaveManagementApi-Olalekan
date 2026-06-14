using EmployeeLeaveManagementApi.Model;
using Microsoft.EntityFrameworkCore;
namespace EmployeeLeaveManagementApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }

    public DbSet<LeaveRequest> LeaveRequests { get; set; }

    public DbSet<LeaveApproval> LeaveApprovals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>()
            .HasMany(e => e.LeaveRequests)
            .WithOne(l => l.Employee)
            .HasForeignKey(l => l.EmployeeId);

        modelBuilder.Entity<LeaveRequest>()
            .HasMany(l => l.Approvals)
            .WithOne(a => a.LeaveRequest)
            .HasForeignKey(a => a.LeaveRequestId);

        base.OnModelCreating(modelBuilder);
    }
}