using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public sealed class RetirementDbContext(DbContextOptions<RetirementDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<RetirementRequest> RetirementRequests => Set<RetirementRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(employee => employee.EmployeeNumber).IsUnique();
            entity.HasIndex(employee => employee.Email).IsUnique();
            entity.Property(employee => employee.EmployeeNumber).IsRequired();
            entity.Property(employee => employee.FirstName).IsRequired();
            entity.Property(employee => employee.LastName).IsRequired();
            entity.Property(employee => employee.Email).IsRequired();
            entity.Property(employee => employee.Department).IsRequired();
        });

        modelBuilder.Entity<RetirementRequest>(entity =>
        {
            entity.HasIndex(request => new { request.EmployeeId, request.Status });
            entity.Property(request => request.Status).HasConversion<string>().HasMaxLength(30);
            entity.HasOne(request => request.Employee)
                .WithMany(employee => employee.RetirementRequests)
                .HasForeignKey(request => request.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
