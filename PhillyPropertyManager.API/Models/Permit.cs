namespace PhillyPropertyManager.API.Models;

public class Permit
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string PermitNumber { get; set; } = string.Empty;
    public string PermitType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ApplicantName { get; set; } = string.Empty;
    public DateTime SubmittedDate { get; set; }
    public decimal? EstimatedCost { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Property Property { get; set; } = null!;
}
