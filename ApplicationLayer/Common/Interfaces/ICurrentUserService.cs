namespace ApplicationLayer.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Phone { get; }
    string? Role { get; }

    string? Username { get; }
    bool IsAuthenticated { get; }
}