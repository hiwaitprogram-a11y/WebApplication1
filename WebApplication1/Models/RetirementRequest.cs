using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public sealed class RetirementRequest
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    public DateOnly RequestedRetirementDate { get; set; }

    [MaxLength(2000)]
    public string? Notes { get; set; }

    public RetirementStatus Status { get; set; } = RetirementStatus.Draft;

    public DateTime? SubmittedAtUtc { get; set; }

    public DateTime? DecisionAtUtc { get; set; }

    [MaxLength(1000)]
    public string? DecisionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
