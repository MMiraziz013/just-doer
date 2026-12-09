namespace DomainLayer.Entities;

public class Label : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Color { get; set; }
}