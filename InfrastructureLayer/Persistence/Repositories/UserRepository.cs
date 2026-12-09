using System.Security.Cryptography;
using System.Text;
using ApplicationLayer.Common.Interfaces;
using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Persistence.Repositories;

public class UserRepository(IDataContext dataContext) : IUserRepository
{

    public async Task<List<User>> GetAllUsers()
    {
        return await dataContext.Users.ToListAsync();
    }

    public async Task<User?> GetUserById(Guid userId)
    {
        var user = await dataContext.Users
            .Where(u => u.Id == userId).FirstOrDefaultAsync();

        return user;
    }

    public async Task<List<User>> GetUsersByIdsAsync(IEnumerable<Guid> userIds)
    {
        var ids = userIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        return await dataContext.Users
            .Where(u => ids.Contains(u.Id) && u.IsActive)
            .ToListAsync();
    }

    public Task<User?> UpdateAsync(User user)
    {
        throw new NotImplementedException();
    }

    public async Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken)
    {
        var hashedToken = HashToken(refreshToken);

        var dbToken = await dataContext.RefreshTokens
            .FirstOrDefaultAsync(t => t.Token == hashedToken);

        return dbToken;
    }

    public async Task<string?> CreateRefreshTokenAsync(Guid userId)
    {
        var bytesForToken = new byte[32];
        RandomNumberGenerator.Fill(bytesForToken);
        var refreshTokenRaw = Convert.ToBase64String(bytesForToken);
        var hashedToken = HashToken(refreshTokenRaw);

        var refreshToken = new RefreshToken
        {
            UserId = userId,
            Token = hashedToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            IsRevoked = false
        };

        dataContext.RefreshTokens.Add(refreshToken);
        var isSaved = await dataContext.SaveChangesAsync();
        return isSaved > 0 ? refreshTokenRaw : null;
    }

    public async Task<bool?> RevokeRefreshTokenAsync(string refreshToken)
    {
        var dbToken = await GetRefreshTokenAsync(refreshToken);
        if (dbToken == null) return null;
        dbToken.IsRevoked = true;
        dataContext.RefreshTokens.Update(dbToken);
        var saved = await dataContext.SaveChangesAsync();
        return saved > 0;
    }

    private static string HashToken(string raw) =>
        Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(raw)))
            .ToLowerInvariant();
}