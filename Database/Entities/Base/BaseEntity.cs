namespace Database.Entities.Base;

public class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime TimeCreated { get; set; } = DateTime.Now;
    public DateTime TimeChanged { get; set; } = DateTime.Now;
}