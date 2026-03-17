namespace LayeredDIP.Domain.Entities;

// Foundation for all entities — pure C#, no framework dependency
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
