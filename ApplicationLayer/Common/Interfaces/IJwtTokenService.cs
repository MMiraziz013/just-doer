using DomainLayer.Entities;

namespace ApplicationLayer.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
