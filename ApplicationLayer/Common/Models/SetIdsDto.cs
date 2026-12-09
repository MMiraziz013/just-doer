namespace ApplicationLayer.Common.Models;

/// <summary>
/// Replaces a many-to-many collection (assignees, labels) with the given ids.
/// </summary>
public class SetIdsDto
{
    public List<Guid> Ids { get; set; } = [];
}
