using DomainLayer.Entities;

namespace ApplicationLayer.Common.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetAllUsers();
    Task<User?> GetUserById(Guid userId);
    Task<List<User>> GetUsersByIdsAsync(IEnumerable<Guid> userIds);

    Task<User?> UpdateAsync(User user);

    Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken);

    Task<string?> CreateRefreshTokenAsync(Guid userId);

    Task<bool?> RevokeRefreshTokenAsync(string refreshToken);
}
