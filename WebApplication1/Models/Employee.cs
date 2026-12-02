using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public sealed class Employee
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string EmployeeNumber { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Department { get; set; } = string.Empty;

    public DateOnly HireDate { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<RetirementRequest> RetirementRequests { get; set; } = new List<RetirementRequest>();
}
