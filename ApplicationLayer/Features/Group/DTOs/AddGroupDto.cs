using Microsoft.AspNetCore.Mvc;

namespace ApplicationLayer.Features.Group.DTOs;

public class AddGroupDto
{
    public string Title { get; set; } = string.Empty;
}