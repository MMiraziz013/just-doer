namespace ApplicationLayer.Features.Label.DTOs;

public class AddLabelDto
{
    public string Title { get; set; } = string.Empty;
    /// <summary>Hex color, e.g. "#ef4444".</summary>
    public string? Color { get; set; }
}
