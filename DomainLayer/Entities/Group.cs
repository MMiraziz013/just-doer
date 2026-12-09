namespace DomainLayer.Entities;

public class Group : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public ICollection<CardItem> CardItems { get; set; } = [];

    public User Creator { get; set; } = null!;
    public Guid CreatedById { get; set; }
}