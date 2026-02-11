namespace PhillyPropertyManager.API.Models;

public class Property
{
    public int Id { get; set; }
    public string ParcelId { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = "Philadelphia";
    public string State { get; set; } = "PA";
    public string ZipCode { get; set; } = string.Empty;
    public string ZoningDistrict { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int? YearBuilt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<Permit> Permits { get; set; } = new();
}
