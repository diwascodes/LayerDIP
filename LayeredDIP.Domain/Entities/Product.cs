namespace LayeredDIP.Domain.Entities;

// Domain entity — shared across all layers via Domain project reference
// NOTE: This is Layered Architecture — entity has public setters (no private enforcement)
// In Clean Architecture this would have private setters + factory method + business rules inside
public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; } = true;
    public string Category { get; set; } = string.Empty;
}
